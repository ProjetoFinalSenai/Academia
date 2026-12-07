
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;

using Academia.Models;
using Academia.Data;
using Academia.ViewModels;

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

    // GET: Aluno/Index
    [Authorize]
    public async Task<IActionResult> Index()
    {
        var usuarioId = _userManager.GetUserId(User);

        var alunos = await _context.Alunos
            .Where(a => a.UsuarioId == usuarioId)
            .ToListAsync();

        return View(alunos);
    }

    // GET: Aluno/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var usuarioId = _userManager.GetUserId(User);

        var aluno = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == id &&
                a.UsuarioId == usuarioId);

        if (aluno == null)
            return NotFound();

        return View(aluno);
    }

    // GET: Aluno/Create
    [AllowAnonymous]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(Index));

        await CarregarPlanos();

        return View();
    }

    // POST: Aluno/Create
    [AllowAnonymous]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        CadastroAlunoViewModel model)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction(nameof(Index));

        if (!ModelState.IsValid)
        {
            await CarregarPlanos();
            return View(model);
        }

        // Verifica CPF duplicado
        bool cpfExiste = await _context.Alunos
            .AnyAsync(a => a.Cpf == model.Cpf);

        if (cpfExiste)
        {
            ModelState.AddModelError(
                nameof(model.Cpf),
                "Este CPF já está cadastrado."
            );

            await CarregarPlanos();
            return View(model);
        }

        // Verifica e-mail duplicado
        var emailExiste = await _userManager
            .FindByEmailAsync(model.Email);

        if (emailExiste != null)
        {
            ModelState.AddModelError(
                nameof(model.Email),
                "Este e-mail já está cadastrado."
            );

            await CarregarPlanos();
            return View(model);
        }

        // Verifica se o plano existe e está ativo
        bool planoExiste = await _context.Planos
            .AnyAsync(p =>
                p.PlanoId == model.PlanoId &&
                p.Ativo == true);

        if (!planoExiste)
        {
            ModelState.AddModelError(
                nameof(model.PlanoId),
                "Selecione um plano válido."
            );

            await CarregarPlanos();
            return View(model);
        }

        // Cria o usuário no Identity
        var usuario = new IdentityUser
        {
            UserName = model.Email,
            Email = model.Email
        };

        var resultado = await _userManager.CreateAsync(
            usuario,
            model.Senha
        );

        if (!resultado.Succeeded)
        {
            foreach (var erro in resultado.Errors)
            {
                ModelState.AddModelError(
                    string.Empty,
                    erro.Description
                );
            }

            await CarregarPlanos();
            return View(model);
        }

        try
        {
            // Cria o registro do aluno
            var aluno = new Aluno
            {
                UsuarioId = usuario.Id,
                Nome = model.Nome,
                Cpf = model.Cpf,
                Telefone = model.Telefone,
                PlanoId = model.PlanoId,
                DataMatricula = DateOnly.FromDateTime(
                    DateTime.Today
                ),
                Ativo = true
            };

            _context.Alunos.Add(aluno);

            await _context.SaveChangesAsync();

            // Adiciona o aluno à Role Aluno
            var resultadoRole = await _userManager
                .AddToRoleAsync(usuario, "Aluno");

            if (!resultadoRole.Succeeded)
            {
                throw new Exception(
                    "Não foi possível atribuir o perfil Aluno."
                );
            }

            // Realiza o login automaticamente
            await _signInManager.SignInAsync(
                usuario,
                isPersistent: false
            );

            return RedirectToAction("Index", "Home");
        }
        catch
        {
            // Remove o registro do aluno, caso tenha sido salvo
            var alunoCriado = await _context.Alunos
                .FirstOrDefaultAsync(a => a.UsuarioId == usuario.Id);

            if (alunoCriado != null)
            {
                _context.Alunos.Remove(alunoCriado);
                await _context.SaveChangesAsync();
            }

            // Remove a conta do Identity
            await _userManager.DeleteAsync(usuario);

            ModelState.AddModelError(
                string.Empty,
                "Não foi possível concluir o cadastro. Tente novamente."
            );

            await CarregarPlanos();
            return View(model);
        }
    }

    // GET: Aluno/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var usuarioId = _userManager.GetUserId(User);

        var aluno = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == id &&
                a.UsuarioId == usuarioId);

        if (aluno == null)
            return NotFound();

        return View(aluno);
    }

    // POST: Aluno/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("AlunoId,Nome,Cpf,Telefone,PlanoId")]
        Aluno aluno)
    {
        var usuarioId = _userManager.GetUserId(User);

        if (id != aluno.AlunoId)
            return NotFound();

        var alunoBanco = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == id &&
                a.UsuarioId == usuarioId);

        if (alunoBanco == null)
            return NotFound();

        // Preserva os dados que o usuário não pode alterar
        if (!ModelState.IsValid)
            return View(alunoBanco);

        bool cpfExiste = await _context.Alunos
            .AnyAsync(a =>
                a.Cpf == aluno.Cpf &&
                a.AlunoId != id);

        if (cpfExiste)
        {
            ModelState.AddModelError(
                nameof(aluno.Cpf),
                "Este CPF já está cadastrado."
            );

            return View(aluno);
        }

        bool planoExiste = await _context.Planos
            .AnyAsync(p =>
                p.PlanoId == aluno.PlanoId &&
                p.Ativo == true);

        if (!planoExiste)
        {
            ModelState.AddModelError(
                nameof(aluno.PlanoId),
                "Selecione um plano válido."
            );

            return View(aluno);
        }

        alunoBanco.Nome = aluno.Nome;
        alunoBanco.Cpf = aluno.Cpf;
        alunoBanco.Telefone = aluno.Telefone;
        alunoBanco.PlanoId = aluno.PlanoId;

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // GET: Aluno/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var usuarioId = _userManager.GetUserId(User);

        var aluno = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == id &&
                a.UsuarioId == usuarioId);

        if (aluno == null)
            return NotFound();

        return View(aluno);
    }

    // POST: Aluno/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var usuarioId = _userManager.GetUserId(User);

        var aluno = await _context.Alunos
            .FirstOrDefaultAsync(a =>
                a.AlunoId == id &&
                a.UsuarioId == usuarioId);

        if (aluno == null)
            return NotFound();

        _context.Alunos.Remove(aluno);

        await _context.SaveChangesAsync();

        // Não exclui a conta do Identity automaticamente.
        // A exclusão da conta deve seguir uma regra própria.

        return RedirectToAction(nameof(Index));
    }

    // Carrega os planos disponíveis
    private async Task CarregarPlanos()
    {
        ViewBag.Planos = await _context.Planos
            .Where(p => p.Ativo == true)
            .ToListAsync();
    }
}
