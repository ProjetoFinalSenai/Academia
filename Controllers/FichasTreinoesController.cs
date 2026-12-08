
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Academia.Models;
using Academia.Data;

public class FichasTreinoController : Controller
{
    private readonly AcademiaContext _context;

    public FichasTreinoController(AcademiaContext context)
    {
        _context = context;
    }

    // GET: FICHASTREINOS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.FichasTreinos.ToListAsync());
    }

    // GET: FICHASTREINOS/Details/5
    public async Task<IActionResult> Details(int? fichaid)
    {
        if (fichaid == null)
        {
            return NotFound();
        }

        var fichastreino = await _context.FichasTreinos
            .FirstOrDefaultAsync(m => m.FichaId == fichaid);
        if (fichastreino == null)
        {
            return NotFound();
        }

        return View(fichastreino);
    }

    // GET: FICHASTREINOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: FICHASTREINOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("FichaId,AlunoId,PersonalId,CriadoPorUsuarioId,Titulo,DataCriacao,Ativa,Aluno,DiasTreinos,Personal,PersonalAluno")] FichasTreino fichastreino)
    {
        if (ModelState.IsValid)
        {
            _context.Add(fichastreino);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(fichastreino);
    }

    // GET: FICHASTREINOS/Edit/5
    public async Task<IActionResult> Edit(int? fichaid)
    {
        if (fichaid == null)
        {
            return NotFound();
        }

        var fichastreino = await _context.FichasTreinos.FindAsync(fichaid);
        if (fichastreino == null)
        {
            return NotFound();
        }
        return View(fichastreino);
    }

    // POST: FICHASTREINOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? fichaid, [Bind("FichaId,AlunoId,PersonalId,CriadoPorUsuarioId,Titulo,DataCriacao,Ativa,Aluno,DiasTreinos,Personal,PersonalAluno")] FichasTreino fichastreino)
    {
        if (fichaid != fichastreino.FichaId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(fichastreino);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!FichasTreinoExists(fichastreino.FichaId))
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
        return View(fichastreino);
    }

    // GET: FICHASTREINOS/Delete/5
    public async Task<IActionResult> Delete(int? fichaid)
    {
        if (fichaid == null)
        {
            return NotFound();
        }

        var fichastreino = await _context.FichasTreinos
            .FirstOrDefaultAsync(m => m.FichaId == fichaid);
        if (fichastreino == null)
        {
            return NotFound();
        }

        return View(fichastreino);
    }

    // POST: FICHASTREINOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? fichaid)
    {
        var fichastreino = await _context.FichasTreinos.FindAsync(fichaid);
        if (fichastreino != null)
        {
            _context.FichasTreinos.Remove(fichastreino);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool FichasTreinoExists(int? fichaid)
    {
        return _context.FichasTreinos.Any(e => e.FichaId == fichaid);
    }
}
