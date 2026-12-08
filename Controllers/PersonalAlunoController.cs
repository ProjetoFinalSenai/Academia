
using Academia.Data;
using Academia.Models;
using Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Academia.Controllers;

[Authorize(Roles = "Administrador,Personal")]
public class PersonalAlunoController : Controller
{
    private readonly AcademiaContext _context;

    public PersonalAlunoController(AcademiaContext context)
    {
        _context = context;
    }

    // ==========================================
    // LISTAR VÍNCULOS
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var consulta = _context.PersonalAlunos
            .Include(pa => pa.Personal)
            .Include(pa => pa.Aluno)
            .AsQueryable();

        // Personal visualiza somente seus próprios alunos
        if (User.IsInRole("Personal"))
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId);

            if (personal == null)
                return Forbid();

            consulta = consulta.Where(
                pa => pa.PersonalId == personal.PersonalId);
        }

        var vinculos = await consulta
            .OrderBy(pa => pa.Personal.Nome)
            .ThenBy(pa => pa.Aluno.Nome)
            .Select(pa => new PersonalAlunoViewModel
            {
                PersonalId = pa.PersonalId,
                AlunoId = pa.AlunoId,
                NomePersonal = pa.Personal.Nome,
                NomeAluno = pa.Aluno.Nome,
                Ativo = pa.Ativo
            })
            .ToListAsync();

        return View(vinculos);
    }

    // ==========================================
    // CADASTRAR VÍNCULO - GET
    // ==========================================

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new PersonalAlunoViewModel();

        // Identifica o personal logado
        if (User.IsInRole("Personal"))
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var personal = await _context.Personais
                .FirstOrDefaultAsync(p =>
                    p.UsuarioId == usuarioId &&
                    p.Ativo == true);

            if (personal == null)
                return Forbid();

            model.PersonalId = personal.PersonalId;
            model.NomePersonal = personal.Nome;
        }

        await CarregarListas(model);

        return View(model);
    }

    // ==========================================
    // CADASTRAR VÍNCULO - POST
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        PersonalAlunoViewModel model)
    {
        // O personal é identificado pelo usuário logado
        if (User.IsInRole("Personal"))
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var personal = await _context.Personais
                .FirstOrDefaultAsync(p =>
                    p.UsuarioId == usuarioId &&
                    p.Ativo == true);

            if (personal == null)
                return Forbid();

            // Não permite escolher outro personal
            model.PersonalId = personal.PersonalId;

            ModelState.Remove(nameof(model.PersonalId));
        }

        // Verifica se o personal existe e está ativo
        var personalValido = await _context.Personais
            .AnyAsync(p =>
                p.PersonalId == model.PersonalId &&
                p.Ativo == true);

        // Verifica se o aluno existe e está ativo
        var alunoValido = await _context.Alunos
            .AnyAsync(a =>
                a.AlunoId == model.AlunoId &&
                a.Ativo == true);

        if (!personalValido)
        {
            ModelState.AddModelError(
                "",
                "Personal não encontrado ou inativo.");
        }

        if (!alunoValido)
        {
            ModelState.AddModelError(
                nameof(model.AlunoId),
                "Aluno não encontrado ou inativo.");
        }

        if (ModelState.IsValid)
        {
            // Verifica se já existe o vínculo
            var vinculoExistente = await _context.PersonalAlunos
                .FirstOrDefaultAsync(pa =>
                    pa.PersonalId == model.PersonalId &&
                    pa.AlunoId == model.AlunoId);

            if (vinculoExistente != null)
            {
                // Já está vinculado
                if (vinculoExistente.Ativo == true)
                {
                    ModelState.AddModelError(
                        "",
                        "Este aluno já está vinculado a esse personal.");
                }
                else
                {
                    // Reativa o vínculo
                    vinculoExistente.Ativo = true;

                    await _context.SaveChangesAsync();

                    TempData["Sucesso"] =
                        "Vínculo reativado com sucesso!";

                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                // Cria um novo vínculo
                var novoVinculo = new PersonalAluno
                {
                    PersonalId = model.PersonalId,
                    AlunoId = model.AlunoId,
                    Ativo = true
                };

                _context.PersonalAlunos.Add(novoVinculo);

                await _context.SaveChangesAsync();

                TempData["Sucesso"] =
                    "Aluno vinculado com sucesso!";

                return RedirectToAction(nameof(Index));
            }
        }

        // Recarrega os dados para a View caso haja erros
        await CarregarListas(model);

        return View(model);
    }

    // ==========================================
    // ATIVAR / DESATIVAR VÍNCULO
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarStatus(
        int personalId,
        int alunoId)
    {
        var vinculo = await _context.PersonalAlunos
            .FirstOrDefaultAsync(pa =>
                pa.PersonalId == personalId &&
                pa.AlunoId == alunoId);

        if (vinculo == null)
        {
            TempData["Erro"] = "Vínculo não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        // Personal só pode alterar seus próprios vínculos
        if (User.IsInRole("Personal"))
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var personal = await _context.Personais
                .FirstOrDefaultAsync(p =>
                    p.UsuarioId == usuarioId);

            if (personal == null ||
                personal.PersonalId != vinculo.PersonalId)
            {
                return Forbid();
            }
        }

        vinculo.Ativo = vinculo.Ativo != true;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = vinculo.Ativo == true
            ? "Vínculo ativado com sucesso!"
            : "Vínculo desativado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // EXCLUIR VÍNCULO
    // ==========================================

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(
        int personalId,
        int alunoId)
    {
        var vinculo = await _context.PersonalAlunos
            .FirstOrDefaultAsync(pa =>
                pa.PersonalId == personalId &&
                pa.AlunoId == alunoId);

        if (vinculo == null)
        {
            TempData["Erro"] = "Vínculo não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        // Personal só pode excluir seus próprios vínculos
        if (User.IsInRole("Personal"))
        {
            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var personal = await _context.Personais
                .FirstOrDefaultAsync(p =>
                    p.UsuarioId == usuarioId);

            if (personal == null ||
                personal.PersonalId != vinculo.PersonalId)
            {
                return Forbid();
            }
        }

        // Verifica se existem fichas associadas ao vínculo
        bool possuiFichas = await _context.FichasTreinos
            .AnyAsync(f =>
                f.PersonalId == personalId &&
                f.AlunoId == alunoId);

        if (possuiFichas)
        {
            TempData["Erro"] =
                "Não é possível excluir este vínculo porque existem fichas de treino associadas a ele. Você pode desativá-lo para preservar o histórico.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            _context.PersonalAlunos.Remove(vinculo);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Vínculo excluído com sucesso!";
        }
        catch (DbUpdateException)
        {
            TempData["Erro"] =
                "Não foi possível excluir o vínculo porque existem outros registros associados a ele.";
        }

        return RedirectToAction(nameof(Index));
    }

    // ==========================================
    // CARREGAR LISTAS DOS FORMULÁRIOS
    // ==========================================

    private async Task CarregarListas(
        PersonalAlunoViewModel model)
    {
        // Carrega somente alunos ativos
        model.AlunosDisponiveis = await _context.Alunos
            .Where(a => a.Ativo == true)
            .OrderBy(a => a.Nome)
            .Select(a => new SelectListItem
            {
                Value = a.AlunoId.ToString(),
                Text = a.Nome
            })
            .ToListAsync();

        // Administrador pode escolher o personal
        if (User.IsInRole("Administrador"))
        {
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
        else
        {
            model.PersonaisDisponiveis =
                new List<SelectListItem>();
        }
    }
}
