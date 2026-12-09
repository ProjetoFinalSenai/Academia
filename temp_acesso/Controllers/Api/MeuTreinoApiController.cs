using Academia.Data;
using Academia.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Academia.Controllers.Api;

[ApiController]
[Route("api/meu-treino")]
public class MeuTreinoApiController : ControllerBase
{
    private readonly AcademiaContext _db;
    private readonly UserManager<IdentityUser> _users;

    public MeuTreinoApiController(AcademiaContext db, UserManager<IdentityUser> users)
    {
        _db = db;
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = _users.GetUserId(User);
        if (userId == null) return Unauthorized();

        var aluno = await _db.Set<Aluno>().AsNoTracking()
            .FirstOrDefaultAsync(a => a.UsuarioId == userId);
        if (aluno == null)
            return NotFound(new { mensagem = "Esta conta não está vinculada a um aluno." });

        var ficha = await _db.Set<FichasTreino>().AsNoTracking()
            .Where(f => f.AlunoId == aluno.AlunoId && f.Ativa == true)
            .OrderByDescending(f => f.DataCriacao)
            .Select(f => new
            {
                f.Titulo,
                personal = f.Personal.Nome,
                dias = f.DiasTreinos.OrderBy(d => d.Ordem).Select(d => new
                {
                    d.Nome,
                    exercicios = d.FichaExercicios.Select(x => new
                    {
                        nome = x.Exercicio.Nome,
                        grupo = x.Exercicio.GrupoMuscular,
                        x.Series, x.Repeticoes, x.CargaKg, x.IntervaloSegundos
                    })
                })
            })
            .FirstOrDefaultAsync();

        return Ok(new { aluno = aluno.Nome, ficha });
    }
}
