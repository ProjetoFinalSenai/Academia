using Academia.Data;
using Academia.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers.Api;

[ApiController]
[Route("api/planos")]
public class PlanosApiController : ControllerBase
{
    private readonly AcademiaContext _db;
    public PlanosApiController(AcademiaContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Set<Plano>().AsNoTracking()
            .Where(p => p.Ativo != false)
            .OrderBy(p => p.ValorMensal)
            .Select(p => new { p.PlanoId, p.Nome, p.ValorMensal, p.DuracaoMeses })
            .ToListAsync());
}
