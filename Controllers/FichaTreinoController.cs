
using Academia.Data;
using Academia.Models;
using Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers;

[Authorize]
public class FichaTreinoController : Controller
{
    private readonly AcademiaContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public FichaTreinoController(
        AcademiaContext context,
        UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Lista apenas as fichas que o usuário pode visualizar.
    public async Task<IActionResult> Index()
    {
        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        IQueryable<FichasTreino> consulta = _context.FichasTreinos
            .Include(f => f.Aluno)
            .Include(f => f.Personal)
            .Include(f => f.DiasTreinos)
                .ThenInclude(d => d.FichaExercicios)
                    .ThenInclude(fe => fe.Exercicio);

        if (User.IsInRole("Aluno"))
        {
            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId);

            if (aluno == null)
                return Forbid();

            consulta = consulta.Where(f => f.AlunoId == aluno.AlunoId);
        }
        else if (User.IsInRole("Personal"))
        {
            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (personal == null)
                return Forbid();

            var alunosVinculados = _context.PersonalAlunos
                .Where(pa =>
                    pa.PersonalId == personal.PersonalId &&
                    pa.Ativo == true)
                .Select(pa => pa.AlunoId);

            consulta = consulta.Where(f =>
                f.PersonalId == personal.PersonalId &&
                alunosVinculados.Contains(f.AlunoId));
        }
        else if (User.IsInRole("Administrador"))
        {
            // Administrador pode criar fichas, mas não recebe
            // acesso automático às fichas privadas.
            return View(new List<FichaTreinoViewModel>());
        }
        else
        {
            return Forbid();
        }

        var fichas = await consulta
            .OrderByDescending(f => f.DataCriacao)
            .Select(f => new FichaTreinoViewModel
            {
                FichaId = f.FichaId,
                Titulo = f.Titulo,
                DataCriacao = f.DataCriacao,
                Ativa = f.Ativa,
                AlunoId = f.AlunoId,
                PersonalId = f.PersonalId,
                NomeAluno = f.Aluno.Nome,
                NomePersonal = f.Personal.Nome
            })
            .ToListAsync();

        return View(fichas);
    }

    // Exibe uma ficha somente para o aluno ou personal autorizado.
    public async Task<IActionResult> Details(int id)
    {
        var ficha = await ObterFichaAutorizada(id);

        if (ficha == null)
            return NotFound();

        return View(ficha);
    }

    // Formulário de criação.
    [Authorize(Roles = "Administrador,Personal")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new FichaTreinoViewModel();

        model.Dias.Add(new DiaTreinoViewModel
        {
            Nome = "Treino A",
            Ordem = 1,
            Exercicios = new List<ExercicioTreinoViewModel>
            {
                new()
            }
        });

        await CarregarListas(model);

        return View(model);
    }

    // Recebe e salva a ficha.
    [Authorize(Roles = "Administrador,Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FichaTreinoViewModel model)
    {
        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return Challenge();

        var personal = await ObterPersonalDaFicha(model, usuarioId);

        if (personal == null)
        {
            ModelState.AddModelError(
                "",
                "Não foi possível identificar um personal responsável válido.");
        }

        var aluno = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == model.AlunoId &&
                a.Ativo == true);

        if (aluno == null)
        {
            ModelState.AddModelError(
                nameof(model.AlunoId),
                "Aluno não encontrado ou inativo.");
        }

        if (personal != null && aluno != null)
        {
            var vinculoAtivo = await _context.PersonalAlunos
                .AnyAsync(pa =>
                    pa.PersonalId == personal.PersonalId &&
                    pa.AlunoId == aluno.AlunoId &&
                    pa.Ativo == true);

            if (!vinculoAtivo)
            {
                ModelState.AddModelError(
                    "",
                    "O personal selecionado não possui vínculo ativo com esse aluno.");
            }
        }

        if (model.Dias == null || !model.Dias.Any())
        {
            ModelState.AddModelError(
                nameof(model.Dias),
                "Adicione pelo menos um dia de treino.");
        }
        else
        {
            foreach (var dia in model.Dias)
            {
                if (dia.Exercicios == null || !dia.Exercicios.Any())
                {
                    ModelState.AddModelError(
                        "",
                        $"Adicione pelo menos um exercício ao dia {dia.Nome}.");
                    continue;
                }

                foreach (var exercicio in dia.Exercicios)
                {
                    var existe = await _context.Exercicios.AnyAsync(e =>
                        e.ExercicioId == exercicio.ExercicioId &&
                        e.Ativo == true);

                    if (!existe)
                    {
                        ModelState.AddModelError(
                            "",
                            "Um dos exercícios selecionados não existe ou está inativo.");
                    }
                }
            }
        }

        if (!ModelState.IsValid || personal == null || aluno == null)
        {
            await CarregarListas(model);
            return View(model);
        }

        var vinculo = await _context.PersonalAlunos
            .FirstAsync(pa =>
                pa.PersonalId == personal.PersonalId &&
                pa.AlunoId == aluno.AlunoId &&
                pa.Ativo == true);

        var ficha = new FichasTreino
        {
            AlunoId = aluno.AlunoId,
            PersonalId = personal.PersonalId,
            PersonalAluno = vinculo,
            Titulo = model.Titulo.Trim(),
            DataCriacao = DateTime.Now,
            Ativa = true,

            // Nunca receber este valor do formulário.
            CriadoPorUsuarioId = usuarioId
        };

        foreach (var diaModel in model.Dias.OrderBy(d => d.Ordem))
        {
            var dia = new DiasTreino
            {
                Nome = diaModel.Nome.Trim(),
                Ordem = diaModel.Ordem
            };

            foreach (var exercicioModel in diaModel.Exercicios)
            {
                dia.FichaExercicios.Add(new FichaExercicio
                {
                    ExercicioId = exercicioModel.ExercicioId,
                    Series = exercicioModel.Series,
                    Repeticoes = exercicioModel.Repeticoes,
                    CargaKg = exercicioModel.CargaKg,
                    IntervaloSegundos = exercicioModel.IntervaloSegundos
                });
            }

            ficha.DiasTreinos.Add(dia);
        }

        _context.FichasTreinos.Add(ficha);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Ficha de treino criada com sucesso!";

        // Administrador não deve ser encaminhado para uma tela
        // que lhe dê acesso à ficha privada.
        if (User.IsInRole("Administrador"))
            return RedirectToAction(nameof(Create));

        return RedirectToAction(nameof(Details), new { id = ficha.FichaId });
    }


    // ==========================================
    // EXCLUIR FICHA DE TREINO
    // ==========================================

    [Authorize(Roles = "Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        // Verifica se o personal tem autorização
        // para acessar esta ficha
        var ficha = await ObterFichaAutorizada(id);

        if (ficha == null)
        {
            TempData["Erro"] = "Ficha de treino não encontrada ou acesso não autorizado.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            // Busca os dias da ficha
            var dias = await _context.DiasTreinos
                .Where(d => d.FichaId == id)
                .ToListAsync();

            var diasIds = dias
                .Select(d => d.DiaTreinoId)
                .ToList();

            // Busca os exercícios associados aos dias
            var exercicios = await _context.FichaExercicios
                .Where(fe => diasIds.Contains(fe.DiaTreinoId))
                .ToListAsync();

            // Remove primeiro os exercícios
            _context.FichaExercicios.RemoveRange(exercicios);

            // Depois remove os dias
            _context.DiasTreinos.RemoveRange(dias);

            // Por último remove a ficha
            _context.FichasTreinos.Remove(ficha);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Ficha de treino excluída com sucesso!";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir a ficha de treino devido a registros associados.";
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task<FichasTreino?> ObterFichaAutorizada(int id)
    {
        var usuarioId = _userManager.GetUserId(User);

        if (string.IsNullOrEmpty(usuarioId))
            return null;

        var consulta = _context.FichasTreinos
            .Include(f => f.Aluno)
            .Include(f => f.Personal)
            .Include(f => f.DiasTreinos)
                .ThenInclude(d => d.FichaExercicios)
                    .ThenInclude(fe => fe.Exercicio)
            .AsQueryable();

        if (User.IsInRole("Aluno"))
        {
            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId);

            if (aluno == null)
                return null;

            return await consulta.FirstOrDefaultAsync(f =>
                f.FichaId == id &&
                f.AlunoId == aluno.AlunoId);
        }

        if (User.IsInRole("Personal"))
        {
            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (personal == null)
                return null;

            var alunosVinculados = _context.PersonalAlunos
                .Where(pa =>
                    pa.PersonalId == personal.PersonalId &&
                    pa.Ativo == true)
                .Select(pa => pa.AlunoId);

            return await consulta.FirstOrDefaultAsync(f =>
                f.FichaId == id &&
                f.PersonalId == personal.PersonalId &&
                alunosVinculados.Contains(f.AlunoId));
        }

        // Administrador não recebe acesso automático às fichas.
        return null;
    }

    private async Task<Personal?> ObterPersonalDaFicha(
        FichaTreinoViewModel model,
        string usuarioId)
    {
        if (User.IsInRole("Personal"))
        {
            return await _context.Personais.FirstOrDefaultAsync(p =>
                p.UsuarioId == usuarioId &&
                p.Ativo == true);
        }

        if (User.IsInRole("Administrador"))
        {
            return await _context.Personais.FirstOrDefaultAsync(p =>
                p.PersonalId == model.PersonalId &&
                p.Ativo == true);
        }

        return null;
    }

    private async Task CarregarListas(FichaTreinoViewModel model)
    {
        var usuarioId = _userManager.GetUserId(User);

        model.AlunosDisponiveis = new List<SelectListItem>();
        model.PersonaisDisponiveis = new List<SelectListItem>();

        if (User.IsInRole("Personal") && !string.IsNullOrEmpty(usuarioId))
        {
            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (personal != null)
            {
                model.PersonalId = personal.PersonalId;

                model.PersonaisDisponiveis.Add(new SelectListItem
                {
                    Value = personal.PersonalId.ToString(),
                    Text = personal.Nome
                });

                var alunosIds = _context.PersonalAlunos
                    .Where(pa =>
                        pa.PersonalId == personal.PersonalId &&
                        pa.Ativo == true)
                    .Select(pa => pa.AlunoId);

                model.AlunosDisponiveis = await _context.Alunos
                    .Where(a =>
                        a.Ativo == true &&
                        alunosIds.Contains(a.AlunoId))
                    .OrderBy(a => a.Nome)
                    .Select(a => new SelectListItem
                    {
                        Value = a.AlunoId.ToString(),
                        Text = a.Nome
                    })
                    .ToListAsync();
            }
        }
        else if (User.IsInRole("Administrador"))
        {
            model.AlunosDisponiveis = await _context.Alunos
                .Where(a => a.Ativo == true)
                .OrderBy(a => a.Nome)
                .Select(a => new SelectListItem
                {
                    Value = a.AlunoId.ToString(),
                    Text = a.Nome
                })
                .ToListAsync();

            model.PersonaisDisponiveis = await _context.Personais
                .Where(p => p.Ativo == true)
                .OrderBy(p => p.Nome)
                .Select(p => new SelectListItem
                {
                    Value = p.PersonalId.ToString(),
                    Text = p.Nome
                })
                .ToListAsync();
        }

        model.ExerciciosDisponiveis = await _context.Exercicios
            .Where(e => e.Ativo == true)
            .OrderBy(e => e.Nome)
            .Select(e => new SelectListItem
            {
                Value = e.ExercicioId.ToString(),
                Text = e.Nome + " - " + e.GrupoMuscular
            })
            .ToListAsync();
    }
}
