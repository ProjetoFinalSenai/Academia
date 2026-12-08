
using Academia.Data;
using Academia.Models;
using Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class PersonalController : Controller
    {
        private readonly AcademiaContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public PersonalController(
            AcademiaContext context,
            UserManager<IdentityUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // GET: Personal
        public async Task<IActionResult> Index()
        {
            var personais = await _context.Personais
                .AsNoTracking()
                .OrderBy(p => p.Nome)
                .ToListAsync();

            return View(personais);
        }

        // GET: Personal/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var personal = await _context.Personais
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PersonalId == id);

            if (personal == null)
                return NotFound();

            var usuario = await _userManager
                .FindByIdAsync(personal.UsuarioId);

            ViewBag.Email = usuario?.Email;

            return View(personal);
        }

        // GET: Personal/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Personal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            PersonalCreateViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Verifica se o CREF já está cadastrado
            var crefExiste = await _context.Personais
                .AnyAsync(p => p.Cref == model.Cref);

            if (crefExiste)
            {
                ModelState.AddModelError(
                    nameof(model.Cref),
                    "Este CREF já está cadastrado.");

                return View(model);
            }

            // Verifica se o e-mail já existe
            var emailExiste = await _userManager
                .FindByEmailAsync(model.Email);

            if (emailExiste != null)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Este e-mail já está cadastrado.");

                return View(model);
            }

            // Cria a conta no Identity
            var usuario = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                EmailConfirmed = true
            };

            var resultado = await _userManager
                .CreateAsync(usuario, model.Senha);

            if (!resultado.Succeeded)
            {
                foreach (var erro in resultado.Errors)
                    ModelState.AddModelError("", erro.Description);

                return View(model);
            }

            // Garante que a Role Personal exista
            if (!await _roleManager.RoleExistsAsync("Personal"))
            {
                var criarRole = await _roleManager.CreateAsync(
                    new IdentityRole("Personal"));

                if (!criarRole.Succeeded)
                {
                    await _userManager.DeleteAsync(usuario);

                    foreach (var erro in criarRole.Errors)
                        ModelState.AddModelError("", erro.Description);

                    return View(model);
                }
            }

            // Atribui a Role ao usuário
            var resultadoRole = await _userManager
                .AddToRoleAsync(usuario, "Personal");

            if (!resultadoRole.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                foreach (var erro in resultadoRole.Errors)
                    ModelState.AddModelError("", erro.Description);

                return View(model);
            }

            // Cria o registro na tabela Personais
            var personal = new Personal
            {
                UsuarioId = usuario.Id,
                Nome = model.Nome,
                Cref = model.Cref,
                Especialidade = model.Especialidade,
                Ativo = true
            };

            try
            {
                _context.Personais.Add(personal);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // Remove a conta Identity se o cadastro do
                // personal falhar.
                await _userManager.DeleteAsync(usuario);

                ModelState.AddModelError(
                    "",
                    "Não foi possível cadastrar o personal.");

                return View(model);
            }

            TempData["Sucesso"] =
                "Personal cadastrado com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        // GET: Personal/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var personal = await _context.Personais
                .FindAsync(id);

            if (personal == null)
                return NotFound();

            return View(personal);
        }

        // POST: Personal/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Personal personal)
        {
            if (id != personal.PersonalId)
                return NotFound();

            if (!ModelState.IsValid)
                return View(personal);

            var crefExiste = await _context.Personais
                .AnyAsync(p =>
                    p.Cref == personal.Cref &&
                    p.PersonalId != id);

            if (crefExiste)
            {
                ModelState.AddModelError(
                    nameof(personal.Cref),
                    "Este CREF já está cadastrado.");

                return View(personal);
            }

            var personalBanco = await _context.Personais
                .FirstOrDefaultAsync(p => p.PersonalId == id);

            if (personalBanco == null)
                return NotFound();

            // Atualiza somente os dados permitidos
            personalBanco.Nome = personal.Nome;
            personalBanco.Cref = personal.Cref;
            personalBanco.Especialidade = personal.Especialidade;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] =
                "Personal atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Personal/AlterarStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AlterarStatus(int id)
        {
            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.PersonalId == id);

            if (personal == null)
                return NotFound();

            personal.Ativo = personal.Ativo != true;

            await _context.SaveChangesAsync();

            TempData["Sucesso"] = personal.Ativo == true
                ? "Personal ativado com sucesso!"
                : "Personal inativado com sucesso!";

            return RedirectToAction(nameof(Index));
        }

        // POST: Personal/Excluir/5
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Excluir(int id)
        {
            var personal = await _context.Personais
                .FirstOrDefaultAsync(p => p.PersonalId == id);

            if (personal == null)
            {
                TempData["Erro"] = "Personal não encontrado.";
                return RedirectToAction(nameof(Index));
            }

            // Verifica se existem vínculos com alunos
            bool possuiVinculos = await _context.PersonalAlunos
                .AnyAsync(pa => pa.PersonalId == id);

            // Verifica se existem fichas de treino associadas
            bool possuiFichas = await _context.FichasTreinos
                .AnyAsync(f => f.PersonalId == id);

            if (possuiVinculos || possuiFichas)
            {
                TempData["Erro"] =
                    "Não é possível excluir este personal, pois existem vínculos com alunos ou fichas de treino associados a ele.";

                return RedirectToAction(nameof(Index));
            }

            string usuarioId = personal.UsuarioId;

            try
            {
                // 1. Exclui primeiro o registro da tabela Personais
                _context.Personais.Remove(personal);

                await _context.SaveChangesAsync();

                // 2. Localiza o usuário correspondente no Identity
                var usuario = await _userManager
                    .FindByIdAsync(usuarioId);

                if (usuario != null)
                {
                    // 3. Exclui a conta do Identity
                    var resultado = await _userManager
                        .DeleteAsync(usuario);

                    if (!resultado.Succeeded)
                    {
                        // Tenta restaurar o registro do personal
                        _context.Entry(personal).State =
                            EntityState.Added;

                        await _context.SaveChangesAsync();

                        TempData["Erro"] = string.Join(
                            " | ",
                            resultado.Errors.Select(e => e.Description));

                        return RedirectToAction(nameof(Index));
                    }
                }

                TempData["Sucesso"] =
                    "Personal excluído com sucesso!";
            }
            catch (DbUpdateException)
            {
                // Se a exclusão do Identity falhar por uma
                // restrição de chave estrangeira, tenta restaurar
                // o registro do personal.
                if (_context.Entry(personal).State == EntityState.Detached ||
                    _context.Entry(personal).State == EntityState.Deleted)
                {
                    _context.Entry(personal).State =
                        EntityState.Added;

                    await _context.SaveChangesAsync();
                }

                TempData["Erro"] =
                    "Não foi possível excluir o personal. Existem outros registros associados a ele.";
            }
            catch (Exception)
            {
                TempData["Erro"] =
                    "Ocorreu um erro inesperado ao excluir o personal.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
