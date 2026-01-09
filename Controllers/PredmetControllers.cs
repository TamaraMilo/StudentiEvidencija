using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studenti_evidenciaja.Models;
using Studenti_evidenciaja.Data;
using Studenti_evidenciaja.DTO;

[ApiController]
[Route("api/[controller]")]
public class PredmetiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PredmetiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PredmetReadDto>>> GetAll()
    {
        var predmeti = await _context.Predmeti
            .OrderBy(p => p.Naziv)
            .Select(p => new PredmetReadDto
            {
                PredmetId = p.PredmetId,
                Naziv = p.Naziv,
                Espb = p.Espb
            })
            .ToListAsync();

        return Ok(predmeti);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PredmetReadDto>> GetById(int id)
    {
        var predmet = await _context.Predmeti
            .Where(p => p.PredmetId == id)
            .Select(p => new PredmetReadDto
            {
                PredmetId = p.PredmetId,
                Naziv = p.Naziv,
                Espb = p.Espb
            })
            .FirstOrDefaultAsync();

        if (predmet == null)
            return NotFound(new { message = "Predmet nije pronađen." });

        return Ok(predmet);
    }

    [HttpPost]
    public async Task<ActionResult<PredmetReadDto>> Create([FromBody] PredmetCreateDto dto)
    {
        var entity = new Predmet
        {
            Naziv = dto.Naziv,
            Espb = dto.Espb
        };

        _context.Predmeti.Add(entity);
        await _context.SaveChangesAsync();

        var result = new PredmetReadDto
        {
            PredmetId = entity.PredmetId,
            Naziv = entity.Naziv,
            Espb = entity.Espb
        };

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PredmetUpdateDto dto)
    {

        var entity = await _context.Predmeti.FirstOrDefaultAsync(p => p.PredmetId == id);
        if (entity == null)
            return NotFound(new { message = "Predmet nije pronađen." });

        entity.Naziv = dto.Naziv;
        entity.Espb = dto.Espb;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Predmeti
                .FirstOrDefaultAsync(p => p.PredmetId == id);

        if (entity == null)
            return NotFound(new { message = "Predmet nije pronađen." });
        
        // Ukoliko postoji reeferenca ka polozenim predmetima ili ne moze brisanje ili obrisati i njih

        var hasReferences = await _context.PolozeniPredmeti.AnyAsync(pp => pp.PredmetId == id);
        if (hasReferences)
            return BadRequest(new { message = "Ne može brisanje: postoje položeni predmeti za ovaj predmet." });

        _context.Predmeti.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
