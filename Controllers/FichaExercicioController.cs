
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Academia.Models;
using Academia.Data;

public class FichaExercicioController : Controller
{
    private readonly AcademiaContext _context;

    public FichaExercicioController(AcademiaContext context)
    {
        _context = context;
    }

    // GET: FICHAEXERCICIOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.FichaExercicios.ToListAsync());
    }

    // GET: FICHAEXERCICIOS/Details/5
    public async Task<IActionResult> Details(int? fichaexercicioid)
    {
        if (fichaexercicioid == null)
        {
            return NotFound();
        }

        var fichaexercicio = await _context.FichaExercicios
            .FirstOrDefaultAsync(m => m.FichaExercicioId == fichaexercicioid);
        if (fichaexercicio == null)
        {
            return NotFound();
        }

        return View(fichaexercicio);
    }

    // GET: FICHAEXERCICIOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FICHAEXERCICIOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FichaExercicioId,DiaTreinoId,ExercicioId,Series,Repeticoes,CargaKg,IntervaloSegundos,DiaTreino,Exercicio")] FichaExercicio fichaexercicio)
    {
        if (ModelState.IsValid)
        {
            _context.Add(fichaexercicio);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(fichaexercicio);
    }

    // GET: FICHAEXERCICIOS/Edit/5
    public async Task<IActionResult> Edit(int? fichaexercicioid)
    {
        if (fichaexercicioid == null)
        {
            return NotFound();
        }

        var fichaexercicio = await _context.FichaExercicios.FindAsync(fichaexercicioid);
        if (fichaexercicio == null)
        {
            return NotFound();
        }
        return View(fichaexercicio);
    }

    // POST: FICHAEXERCICIOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? fichaexercicioid, [Bind("FichaExercicioId,DiaTreinoId,ExercicioId,Series,Repeticoes,CargaKg,IntervaloSegundos,DiaTreino,Exercicio")] FichaExercicio fichaexercicio)
    {
        if (fichaexercicioid != fichaexercicio.FichaExercicioId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(fichaexercicio);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FichaExercicioExists(fichaexercicio.FichaExercicioId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(fichaexercicio);
    }

    // GET: FICHAEXERCICIOS/Delete/5
    public async Task<IActionResult> Delete(int? fichaexercicioid)
    {
        if (fichaexercicioid == null)
        {
            return NotFound();
        }

        var fichaexercicio = await _context.FichaExercicios
            .FirstOrDefaultAsync(m => m.FichaExercicioId == fichaexercicioid);
        if (fichaexercicio == null)
        {
            return NotFound();
        }

        return View(fichaexercicio);
    }

    // POST: FICHAEXERCICIOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? fichaexercicioid)
    {
        var fichaexercicio = await _context.FichaExercicios.FindAsync(fichaexercicioid);
        if (fichaexercicio != null)
        {
            _context.FichaExercicios.Remove(fichaexercicio);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FichaExercicioExists(int? fichaexercicioid)
    {
        return _context.FichaExercicios.Any(e => e.FichaExercicioId == fichaexercicioid);
    }
}
