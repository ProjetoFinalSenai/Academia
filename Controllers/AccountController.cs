using Academia.Data;
using Academia.Models;
using Academia.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers;

public class AccountController : Controller
{
    private readonly AcademiaContext _context;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly UserManager<IdentityUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public AccountController(
        AcademiaContext context,
        SignInManager<IdentityUser> signInManager,
        UserManager<IdentityUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _signInManager = signInManager;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string senha)
    {
        var resultado = await _signInManager.PasswordSignInAsync(
            email, senha, false, false);

        if (resultado.Succeeded)
            return RedirectToAction("Index", "Home");

        ModelState.AddModelError("", "E-mail ou senha inválidos.");
        return View();
    }

    // CADASTRO DO ALUNO

    [HttpGet]
    public async Task<IActionResult> Cadastrar()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        await CarregarPlanos();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cadastrar(AlunoCadastroViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        if (await _context.Alunos.AnyAsync(a => a.Cpf == model.Cpf))
            ModelState.AddModelError(nameof(model.Cpf), "Este CPF já está cadastrado.");

        var plano = await _context.Planos
            .FirstOrDefaultAsync(p => p.PlanoId == model.PlanoId && p.Ativo == true);

        if (plano == null)
            ModelState.AddModelError(nameof(model.PlanoId), "Selecione um plano válido.");

        if (!ModelState.IsValid)
        {
            await CarregarPlanos(model.PlanoId);
            return View(model);
        }

        var usuario = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var resultado = await _userManager.CreateAsync(usuario, model.Senha);

        if (!resultado.Succeeded)
        {
            foreach (var erro in resultado.Errors)
                ModelState.AddModelError("", erro.Description);

            await CarregarPlanos(model.PlanoId);
            return View(model);
        }

        // Garante que a Role Aluno exista.
        if (!await _roleManager.RoleExistsAsync("Aluno"))
        {
            var roleResult = await _roleManager.CreateAsync(
                new IdentityRole("Aluno"));

            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(usuario);

                foreach (var erro in roleResult.Errors)
                    ModelState.AddModelError("", erro.Description);

                await CarregarPlanos(model.PlanoId);
                return View(model);
            }
        }

        var resultadoRole = await _userManager.AddToRoleAsync(usuario, "Aluno");

        if (!resultadoRole.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);

            foreach (var erro in resultadoRole.Errors)
                ModelState.AddModelError("", erro.Description);

            await CarregarPlanos(model.PlanoId);
            return View(model);
        }

        var aluno = new Aluno
        {
            UsuarioId = usuario.Id,
            Nome = model.Nome,
            Cpf = model.Cpf,
            Telefone = model.Telefone,
            PlanoId = model.PlanoId,
            Ativo = true
        };

        _context.Alunos.Add(aluno);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch
        {
            await _userManager.DeleteAsync(usuario);

            ModelState.AddModelError(
                "",
                "Não foi possível concluir o cadastro. Verifique os dados informados.");

            await CarregarPlanos(model.PlanoId);
            return View(model);
        }

        await _signInManager.SignInAsync(usuario, isPersistent: false);

        return RedirectToAction("Index", "Home");
    }

    private async Task CarregarPlanos(int? planoSelecionado = null)
    {
        var planos = await _context.Planos
            .Where(p => p.Ativo == true)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        ViewBag.Planos = new SelectList(
            planos,
            "PlanoId",
            "Nome",
            planoSelecionado);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Login", "Account");
    }

    // LISTAR TODOS OS USUÁRIOS
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> Usuarios()
    {
        var usuarios = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        return View(usuarios);
    }

    // ABRIR FORMULÁRIO DE REDEFINIÇÃO
    [Authorize(Roles = "Administrador")]
    [HttpGet]
    public async Task<IActionResult> RedefinirSenha(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var usuario = await _userManager.FindByIdAsync(id);

        if (usuario == null)
            return NotFound();

        var model = new RedefinirSenhaViewModel
        {
            UsuarioId = usuario.Id,
            Email = usuario.Email
        };

        return View(model);
    }

    // REDEFINIR SENHA
    [Authorize(Roles = "Administrador")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RedefinirSenha(
        RedefinirSenhaViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var usuario = await _userManager.FindByIdAsync(model.UsuarioId);

        if (usuario == null)
            return NotFound();

        var token = await _userManager.GeneratePasswordResetTokenAsync(usuario);

        var resultado = await _userManager.ResetPasswordAsync(
            usuario,
            token,
            model.NovaSenha
        );

        if (resultado.Succeeded)
        {
            TempData["Sucesso"] = $"Senha de {usuario.Email} redefinida com sucesso!";
            return RedirectToAction(nameof(Usuarios));
        }

        foreach (var erro in resultado.Errors)
            ModelState.AddModelError("", erro.Description);

        model.Email = usuario.Email;

        return View(model);
    }

    // ABRIR A TELA DE ALTERAÇÃO
    [Authorize]
    [HttpGet]
    public IActionResult AlterarSenha()
    {
        return View();
    }

    // ALTERAR A SENHA
    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarSenha(
        AlterarSenhaViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var usuario = await _userManager.GetUserAsync(User);

        if (usuario == null)
            return RedirectToAction("Login");

        var resultado = await _userManager.ChangePasswordAsync(
            usuario,
            model.SenhaAtual,
            model.NovaSenha
        );

        if (resultado.Succeeded)
        {
            TempData["Sucesso"] = "Sua senha foi alterada com sucesso!";
            return RedirectToAction("Index", "Home");
        }

        foreach (var erro in resultado.Errors)
        {
            ModelState.AddModelError("", erro.Description);
        }

        return View(model);
    }
}