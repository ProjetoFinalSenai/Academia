
using Academia.Data;
using Academia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Academia.Controllers
{
    [Authorize(Roles = "Personal,Aluno")]
    public class DiasTreinoController : Controller
    {
        private readonly AcademiaContext _context;

        public DiasTreinoController(AcademiaContext context)
        {
            _context = context;
        }

        // Verifica se o usuário possui autorização para acessar a ficha.
        private async Task<FichasTreino?> ObterFichaAutorizada(
            int fichaId,
            bool permitirAluno = true)
        {
            var ficha = await _context.FichasTreinos
                .FirstOrDefaultAsync(f => f.FichaId == fichaId);

            if (ficha == null)
                return null;

            var usuarioId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(usuarioId))
                return null;

            // PERSONAL
            if (User.IsInRole("Personal"))
            {
                var personal = await _context.Personais
                    .FirstOrDefaultAsync(p =>
                        p.UsuarioId == usuarioId &&
                        p.Ativo == true);

                if (personal == null)
                    return null;

                bool possuiVinculo = await _context.PersonalAlunos
                    .AnyAsync(pa =>
                        pa.PersonalId == personal.PersonalId &&
                        pa.AlunoId == ficha.AlunoId &&
                        pa.Ativo == true);

                if (ficha.PersonalId != personal.PersonalId ||
                    !possuiVinculo)
                {
                    return null;
                }

                return ficha;
            }

            // ALUNO
            if (User.IsInRole("Aluno") && permitirAluno)
            {
                var aluno = await _context.Alunos
                    .FirstOrDefaultAsync(a =>
                        a.UsuarioId == usuarioId &&
                        a.Ativo == true);

                if (aluno == null ||
                    ficha.AlunoId != aluno.AlunoId)
                {
                    return null;
                }

                return ficha;
            }

            // Administrador não possui acesso automático
            // às fichas privadas.
            return null;
        }

        // GET: DiasTreino/Index?fichaId=1
        public async Task<IActionResult> Index(int fichaId)
        {
            var ficha = await ObterFichaAutorizada(fichaId);

            if (ficha == null)
                return NotFound();

            var dias = await _context.DiasTreinos
                .AsNoTracking()
                .Where(d => d.FichaId == fichaId)
                .OrderBy(d => d.Ordem)
                .ToListAsync();

            ViewBag.FichaId = ficha.FichaId;
            ViewBag.FichaTitulo = ficha.Titulo;

            return View(dias);
        }

        // GET: DiasTreino/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var dia = await _context.DiasTreinos
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.DiaTreinoId == id);

            if (dia == null)
                return NotFound();

            var ficha = await ObterFichaAutorizada(dia.FichaId);

            if (ficha == null)
                return NotFound();

            var exercicios = await _context.FichaExercicios
                .AsNoTracking()
                .Include(fe => fe.Exercicio)
                .Where(fe => fe.DiaTreinoId == dia.DiaTreinoId)
                .ToListAsync();

            ViewBag.FichaId = ficha.FichaId;
            ViewBag.FichaTitulo = ficha.Titulo;
            ViewBag.Exercicios = exercicios;

            return View(dia);
        }

        // GET: DiasTreino/Create?fichaId=1
        [Authorize(Roles = "Personal")]
        public async Task<IActionResult> Create(int fichaId)
        {
            var ficha = await ObterFichaAutorizada(
                fichaId,
                permitirAluno: false);

            if (ficha == null)
                return NotFound();

            // Calcula a próxima ordem dentro da ficha.
            int proximaOrdem = await _context.DiasTreinos
                .Where(d => d.FichaId == fichaId)
                .Select(d => (int?)d.Ordem)
                .MaxAsync() ?? 0;

            ViewBag.FichaId = ficha.FichaId;
            ViewBag.FichaTitulo = ficha.Titulo;

            return View(new DiasTreino
            {
                FichaId = ficha.FichaId,
                Ordem = proximaOrdem + 1
            });
        }

        // POST: DiasTreino/Create
        [Authorize(Roles = "Personal")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int fichaId,
            [Bind("Nome")] DiasTreino diaTreino)
        {
            var ficha = await ObterFichaAutorizada(
                fichaId,
                permitirAluno: false);

            if (ficha == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                int ordemAtual = await _context.DiasTreinos
                    .Where(d => d.FichaId == fichaId)
                    .Select(d => (int?)d.Ordem)
                    .MaxAsync() ?? 0;

                ViewBag.FichaId = ficha.FichaId;
                ViewBag.FichaTitulo = ficha.Titulo;

                diaTreino.FichaId = ficha.FichaId;
                diaTreino.Ordem = ordemAtual + 1;

                return View(diaTreino);
            }

            // Calcula a ordem novamente no servidor.
            int proximaOrdem = await _context.DiasTreinos
                .Where(d => d.FichaId == fichaId)
                .Select(d => (int?)d.Ordem)
                .MaxAsync() ?? 0;

            diaTreino.FichaId = ficha.FichaId;
            diaTreino.Ordem = proximaOrdem + 1;

            _context.DiasTreinos.Add(diaTreino);

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Dia de treino cadastrado com sucesso!";

            return RedirectToAction(
                nameof(Index),
                new { fichaId = ficha.FichaId });
        }

        // GET: DiasTreino/Edit/5
        [Authorize(Roles = "Personal")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var dia = await _context.DiasTreinos
                .FirstOrDefaultAsync(d => d.DiaTreinoId == id);

            if (dia == null)
                return NotFound();

            var ficha = await ObterFichaAutorizada(
                dia.FichaId,
                permitirAluno: false);

            if (ficha == null)
                return NotFound();

            ViewBag.FichaId = ficha.FichaId;
            ViewBag.FichaTitulo = ficha.Titulo;

            return View(dia);
        }

        // POST: DiasTreino/Edit/5
        [Authorize(Roles = "Personal")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("DiaTreinoId,Nome,Ordem")] DiasTreino diaTreino)
        {
            if (id != diaTreino.DiaTreinoId)
                return NotFound();

            var diaBanco = await _context.DiasTreinos
                .FirstOrDefaultAsync(d => d.DiaTreinoId == id);

            if (diaBanco == null)
                return NotFound();

            var ficha = await ObterFichaAutorizada(
                diaBanco.FichaId,
                permitirAluno: false);

            if (ficha == null)
                return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.FichaId = ficha.FichaId;
                ViewBag.FichaTitulo = ficha.Titulo;

                diaTreino.FichaId = ficha.FichaId;

                return View(diaTreino);
            }

            // Atualiza somente os campos permitidos.
            diaBanco.Nome = diaTreino.Nome;
            diaBanco.Ordem = diaTreino.Ordem;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Dia de treino atualizado com sucesso!";

            return RedirectToAction(
                nameof(Index),
                new { fichaId = ficha.FichaId });
        }

        // POST: DiasTreino/Excluir/5
        [Authorize(Roles = "Personal")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var dia = await _context.DiasTreinos
                .FirstOrDefaultAsync(d => d.DiaTreinoId == id);

            if (dia == null)
            {
                TempData["Erro"] =
                    "Dia de treino não encontrado.";

                return RedirectToAction("Index", "FichaTreino");
            }

            var ficha = await ObterFichaAutorizada(
                dia.FichaId,
                permitirAluno: false);

            if (ficha == null)
                return NotFound();

            try
            {
                // Busca os exercícios associados ao dia.
                var exercicios = await _context.FichaExercicios
                    .Where(fe => fe.DiaTreinoId == id)
                    .ToListAsync();

                // Remove os registros de exercícios.
                _context.FichaExercicios.RemoveRange(exercicios);

                // Remove o dia.
                _context.DiasTreinos.Remove(dia);

                await _context.SaveChangesAsync();

                // Reorganiza as ordens dos dias restantes.
                var diasRestantes = await _context.DiasTreinos
                    .Where(d => d.FichaId == ficha.FichaId)
                    .OrderBy(d => d.Ordem)
                    .ThenBy(d => d.DiaTreinoId)
                    .ToListAsync();

                for (int i = 0; i < diasRestantes.Count; i++)
                {
                    diasRestantes[i].Ordem = i + 1;
                }

                await _context.SaveChangesAsync();

                TempData["Sucesso"] =
                    "Dia de treino excluído com sucesso!";
            }
            catch (DbUpdateException)
            {
                TempData["Erro"] =
                    "Não foi possível excluir o dia de treino.";
            }

            return RedirectToAction(
                nameof(Index),
                new { fichaId = ficha.FichaId });
        }
    }
}
