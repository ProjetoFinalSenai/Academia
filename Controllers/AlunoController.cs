
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Academia.Models;
using Academia.Data;
using Academia.ViewModels;

namespace Academia.Controllers
{
    [Authorize]
    public class AlunoController : Controller
    {
        private readonly AcademiaContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AlunoController(
            AcademiaContext context,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Index()
        {
            var alunos = await _context.Alunos
                .Include(a => a.Plano)
                .ToListAsync();

            return View(alunos);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var consulta = _context.Alunos
                .Include(a => a.Plano)
                .AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                var usuarioId = _userManager.GetUserId(User);
                consulta = consulta.Where(a => a.UsuarioId == usuarioId);
            }

            var aluno = await consulta
                .FirstOrDefaultAsync(a => a.AlunoId == id);

            if (aluno == null)
                return NotFound();

            return View(aluno);
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CarregarPlanos();
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CadastroAlunoViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CarregarPlanos();
                return View(model);
            }

            bool cpfExiste = await _context.Alunos
                .AnyAsync(a => a.Cpf == model.Cpf);

            if (cpfExiste)
            {
                ModelState.AddModelError("Cpf", "Este CPF já está cadastrado.");
                await CarregarPlanos();
                return View(model);
            }

            bool emailExiste = await _userManager
                .FindByEmailAsync(model.Email) != null;

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Este e-mail já está cadastrado.");
                await CarregarPlanos();
                return View(model);
            }

            bool planoExiste = await _context.Planos.AnyAsync(p =>
                p.PlanoId == model.PlanoId && p.Ativo == true);

            if (!planoExiste)
            {
                ModelState.AddModelError("PlanoId", "Selecione um plano válido.");
                await CarregarPlanos();
                return View(model);
            }

            var usuario = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email
            };

            var resultado = await _userManager.CreateAsync(usuario, model.Senha);

            if (!resultado.Succeeded)
            {
                foreach (var erro in resultado.Errors)
                    ModelState.AddModelError(string.Empty, erro.Description);

                await CarregarPlanos();
                return View(model);
            }

            try
            {
                var aluno = new Aluno
                {
                    UsuarioId = usuario.Id,
                    Nome = model.Nome,
                    Cpf = model.Cpf,
                    Telefone = model.Telefone,
                    PlanoId = model.PlanoId,
                    DataMatricula = DateOnly.FromDateTime(DateTime.Today),
                    Ativo = true
                };

                _context.Alunos.Add(aluno);
                await _context.SaveChangesAsync();

                var resultadoPapel = await _userManager.AddToRoleAsync(usuario, "Aluno");

                if (!resultadoPapel.Succeeded)
                {
                    foreach (var erro in resultadoPapel.Errors)
                        ModelState.AddModelError(string.Empty, erro.Description);

                    _context.Alunos.Remove(aluno);
                    await _context.SaveChangesAsync();

                    await _userManager.DeleteAsync(usuario);

                    await CarregarPlanos();
                    return View(model);
                }

                await _signInManager.SignInAsync(usuario, isPersistent: false);

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                var alunoCriado = await _context.Alunos
                    .FirstOrDefaultAsync(a => a.UsuarioId == usuario.Id);

                if (alunoCriado != null)
                {
                    _context.Alunos.Remove(alunoCriado);
                    await _context.SaveChangesAsync();
                }

                await _userManager.DeleteAsync(usuario);

                ModelState.AddModelError(string.Empty,
                    "Ocorreu um erro ao cadastrar o aluno.");

                await CarregarPlanos();
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var consulta = _context.Alunos.AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                var usuarioId = _userManager.GetUserId(User);
                consulta = consulta.Where(a => a.UsuarioId == usuarioId);
            }

            var aluno = await consulta
                .FirstOrDefaultAsync(a => a.AlunoId == id);

            if (aluno == null)
                return NotFound();

            await CarregarPlanos();

            return View(aluno);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("AlunoId,Nome,Cpf,Telefone,PlanoId")] Aluno aluno)
        {
            if (id != aluno.AlunoId)
                return NotFound();

            var consulta = _context.Alunos.AsQueryable();

            if (!User.IsInRole("Administrador"))
            {
                var usuarioId = _userManager.GetUserId(User);
                consulta = consulta.Where(a => a.UsuarioId == usuarioId);
            }

            var alunoBanco = await consulta
                .FirstOrDefaultAsync(a => a.AlunoId == id);

            if (alunoBanco == null)
                return NotFound();

            // Remove da validação propriedades que não são enviadas pelo formulário.
            ModelState.Remove(nameof(Aluno.UsuarioId));
            ModelState.Remove(nameof(Aluno.Plano));

            if (!ModelState.IsValid)
            {
                await CarregarPlanos();
                return View(aluno);
            }

            bool cpfExiste = await _context.Alunos.AnyAsync(a =>
                a.Cpf == aluno.Cpf &&
                a.AlunoId != aluno.AlunoId);

            if (cpfExiste)
            {
                ModelState.AddModelError("Cpf", "Este CPF já está cadastrado.");
                await CarregarPlanos();
                return View(aluno);
            }

            bool planoExiste = await _context.Planos.AnyAsync(p =>
                p.PlanoId == aluno.PlanoId && p.Ativo == true);

            if (!planoExiste)
            {
                ModelState.AddModelError("PlanoId", "Selecione um plano válido.");
                await CarregarPlanos();
                return View(aluno);
            }

            try
            {
                alunoBanco.Nome = aluno.Nome;
                alunoBanco.Cpf = aluno.Cpf;
                alunoBanco.Telefone = aluno.Telefone;
                alunoBanco.PlanoId = aluno.PlanoId;

                await _context.SaveChangesAsync();

                TempData["Sucesso"] = "Aluno atualizado com sucesso!";

                if (User.IsInRole("Administrador"))
                    return RedirectToAction(nameof(Index));

                return RedirectToAction(nameof(Details),
                    new { id = alunoBanco.AlunoId });
            }
            catch (DbUpdateException)
            {
                ModelState.AddModelError(string.Empty,
                    "Não foi possível salvar as alterações no banco de dados.");

                await CarregarPlanos();
                return View(aluno);
            }
        }


        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var aluno = await _context.Alunos
                .Include(a => a.Plano)
                .FirstOrDefaultAsync(a => a.AlunoId == id);

            if (aluno == null)
                return NotFound();

            return View(aluno);
        }

        [Authorize(Roles = "Administrador")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var aluno = await _context.Alunos
                .FirstOrDefaultAsync(a => a.AlunoId == id);

            if (aluno == null)
                return NotFound();

            _context.Alunos.Remove(aluno);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Aluno excluído com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        private async Task CarregarPlanos()
        {
            ViewBag.Planos = await _context.Planos
                .Where(p => p.Ativo == true)
                .ToListAsync();
        }
    }
}
