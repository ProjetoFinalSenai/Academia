using Academia.Data;
using Academia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers;

[Authorize]
public class ExercicioController : Controller
{
    private readonly AcademiaContext _context;

    public ExercicioController(AcademiaContext context)
    {
        _context = context;
    }

    // LISTAR EXERCÍCIOS
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var consulta = _context.Exercicios.AsQueryable();

        // Alunos visualizam somente exercícios ativos.
        if (User.IsInRole("Aluno"))
        {
            consulta = consulta.Where(e => e.Ativo == true);
        }

        var exercicios = await consulta
            .OrderBy(e => e.GrupoMuscular)
            .ThenBy(e => e.Nome)
            .ToListAsync();

        return View(exercicios);
    }

    // DETALHES
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var exercicio = await _context.Exercicios
            .FirstOrDefaultAsync(e => e.ExercicioId == id);

        if (exercicio == null)
            return NotFound();

        // Alunos não podem consultar exercícios inativos.
        if (User.IsInRole("Aluno") && exercicio.Ativo != true)
            return NotFound();

        return View(exercicio);
    }

    // CADASTRAR - GET
    [Authorize(Roles = "Administrador,Personal")]
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    // CADASTRAR - POST
    [Authorize(Roles = "Administrador,Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nome,GrupoMuscular,Descricao")] Exercicio exercicio)
    {
        if (!ModelState.IsValid)
            return View(exercicio);

        exercicio.Ativo = true;

        _context.Exercicios.Add(exercicio);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Exercício cadastrado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // EDITAR - GET
    [Authorize(Roles = "Administrador,Personal")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var exercicio = await _context.Exercicios
            .FirstOrDefaultAsync(e => e.ExercicioId == id);

        if (exercicio == null)
            return NotFound();

        return View(exercicio);
    }

    // EDITAR - POST
    [Authorize(Roles = "Administrador,Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("ExercicioId,Nome,GrupoMuscular,Descricao")] Exercicio dados)
    {
        if (id != dados.ExercicioId)
            return NotFound();

        if (!ModelState.IsValid)
            return View(dados);

        var exercicio = await _context.Exercicios
            .FirstOrDefaultAsync(e => e.ExercicioId == id);

        if (exercicio == null)
            return NotFound();

        exercicio.Nome = dados.Nome;
        exercicio.GrupoMuscular = dados.GrupoMuscular;
        exercicio.Descricao = dados.Descricao;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Exercício atualizado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // ATIVAR / INATIVAR
    [Authorize(Roles = "Administrador,Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AlterarStatus(int id)
    {
        var exercicio = await _context.Exercicios
            .FirstOrDefaultAsync(e => e.ExercicioId == id);

        if (exercicio == null)
            return NotFound();

        exercicio.Ativo = exercicio.Ativo != true;

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = exercicio.Ativo == true
            ? "Exercício ativado com sucesso!"
            : "Exercício inativado com sucesso!";

        return RedirectToAction(nameof(Index));
    }
}