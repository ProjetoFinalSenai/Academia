
using Academia.Data;
using Academia.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers;

[Authorize(Roles = "Administrador")]
public class PlanoController : Controller
{
    private readonly AcademiaContext _context;

    public PlanoController(AcademiaContext context)
    {
        _context = context;
    }

    // GET: Plano
    public async Task<IActionResult> Index()
    {
        var planos = await _context.Planos
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ToListAsync();

        return View(planos);
    }

    // GET: Plano/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var plano = await _context.Planos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PlanoId == id);

        if (plano == null)
            return NotFound();

        return View(plano);
    }

    // GET: Plano/Create
    public IActionResult Create()
    {
        return View(new Plano
        {
            Ativo = true
        });
    }

    // POST: Plano/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nome,ValorMensal,DuracaoMeses,Ativo")] Plano plano)
    {
        if (!ModelState.IsValid)
            return View(plano);

        // O ID é gerado automaticamente pelo SQL Server.
        _context.Planos.Add(plano);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Plano cadastrado com sucesso!";

        return RedirectToAction(nameof(Index));
    }

    // GET: Plano/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var plano = await _context.Planos.FindAsync(id);

        if (plano == null)
            return NotFound();

        return View(plano);
    }

    // POST: Plano/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("PlanoId,Nome,ValorMensal,DuracaoMeses,Ativo")] Plano plano)
    {
        if (id != plano.PlanoId)
            return NotFound();

        if (!ModelState.IsValid)
            return View(plano);

        try
        {
            _context.Update(plano);
            await _context.SaveChangesAsync();

            TempData["Sucesso"] = "Plano atualizado com sucesso!";

            return RedirectToAction(nameof(Index));
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Planos.AnyAsync(
                p => p.PlanoId == plano.PlanoId))
            {
                return NotFound();
            }

            throw;
        }
    }

    // GET: Plano/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var plano = await _context.Planos
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PlanoId == id);

        if (plano == null)
            return NotFound();

        return View(plano);
    }

    // POST: Plano/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var plano = await _context.Planos.FindAsync(id);

        if (plano == null)
            return NotFound();

        // Não permite excluir planos que possuem alunos vinculados.
        bool possuiAlunos = await _context.Alunos
            .AnyAsync(a => a.PlanoId == id);

        if (possuiAlunos)
        {
            TempData["Erro"] =
                "Não é possível excluir este plano porque existem alunos vinculados a ele. Você pode desativá-lo.";

            return RedirectToAction(nameof(Index));
        }

        _context.Planos.Remove(plano);
        await _context.SaveChangesAsync();

        TempData["Sucesso"] = "Plano excluído com sucesso!";

        return RedirectToAction(nameof(Index));
    }
}
