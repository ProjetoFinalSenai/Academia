using Academia.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers.Api;

public class AulaDto
{
    public int AulaId { get; set; }
    public int DiaSemana { get; set; }
    public string Hora { get; set; } = "";
    public string Modalidade { get; set; } = "";
    public string Professor { get; set; } = "";
    public string Unidade { get; set; } = "";
    public int Vagas { get; set; }
}

[ApiController]
[Route("api/aulas")]
public class AulasApiController : ControllerBase
{
    private readonly AcademiaContext _db;
    public AulasApiController(AcademiaContext db) => _db = db;

    // Usa SQL direto (EF 7), então não precisa mexer no AcademiaContext.
    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _db.Database.SqlQuery<AulaDto>($@"
            SELECT a.AulaId, a.DiaSemana, CONVERT(varchar(5), a.Hora, 108) AS Hora,
                   a.Modalidade, p.Nome AS Professor, a.Unidade, a.Vagas
            FROM Aulas a
            JOIN Personais p ON p.PersonalId = a.PersonalId
            WHERE a.Ativo = 1").ToListAsync());
}
