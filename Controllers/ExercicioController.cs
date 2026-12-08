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

    // EXCLUIR - DELETE

    [Authorize(Roles = "Administrador,Personal")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Excluir(int id)
    {
        var exercicio = await _context.Exercicios
            .FirstOrDefaultAsync(e => e.ExercicioId == id);

        if (exercicio == null)
        {
            TempData["Erro"] = "Exercício não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        // Verifica se o exercício está sendo utilizado em alguma ficha.
        bool estaEmUso = await _context.FichaExercicios
            .AnyAsync(fe => fe.ExercicioId == id);

        if (estaEmUso)
        {
            TempData["Erro"] =
                "Não é possível excluir este exercício, pois ele está associado a uma ou mais fichas de treino.";

            return RedirectToAction(nameof(Index));
        }

        _context.Exercicios.Remove(exercicio);

        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Exercício excluído com sucesso.";

        return RedirectToAction(nameof(Index));
    }

}