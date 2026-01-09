using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studenti_evidenciaja.Data;
using Studenti_evidenciaja.Models;
using Studenti_evidenciaja.DTO;

[ApiController]
[Route("api/[controller]")]
public class PolozeniPredmetiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PolozeniPredmetiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PolozeniPredmetReadDto>>> GetAll([FromQuery] int studentId, [FromQuery] int predmetId)
    {
        var query = _context.PolozeniPredmeti
                    .Where(x => x.StudentId == studentId && x.PredmetId == predmetId);

        var items = await query
            .OrderByDescending(x => x.DatumPolaganja)
            .Select(x => new PolozeniPredmetReadDto
            {
                PolozeniPredmetId = x.PolozeniPredmetId,
                StudentId = x.StudentId,
                StudentIme = x.Student.Ime,
                StudentPrezime = x.Student.Prezime,
                BrojIndeksa = x.Student.BrojIndeksa,
                PredmetId = x.PredmetId,
                PredmetNaziv = x.Predmet.Naziv,
                PredmetEspb = x.Predmet.Espb,
                Ocena = x.Ocena,
                DatumPolaganja = x.DatumPolaganja
            })
            .ToListAsync();

        return Ok(items);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PolozeniPredmetReadDto>> GetById(int id)
    {
        var item = await _context.PolozeniPredmeti
            .Where(x => x.PolozeniPredmetId == id)
            .Select(x => new PolozeniPredmetReadDto
            {
                PolozeniPredmetId = x.PolozeniPredmetId,
                StudentId = x.StudentId,
                StudentIme = x.Student.Ime,
                StudentPrezime = x.Student.Prezime,
                BrojIndeksa = x.Student.BrojIndeksa,
                PredmetId = x.PredmetId,
                PredmetNaziv = x.Predmet.Naziv,
                PredmetEspb = x.Predmet.Espb,
                Ocena = x.Ocena,
                DatumPolaganja = x.DatumPolaganja
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound(new { message = "Položeni predmet nije pronađen." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<PolozeniPredmetReadDto>> Create([FromBody] PolozeniPredmetCreateDto dto)
    {

        // Provera da student postoji
        var studentExists = await _context.Studenti.AnyAsync(s => s.StudentId == dto.StudentId);
        if (!studentExists)
            return BadRequest(new { message = "StudentId ne postoji." });

        // Provera da predmet postoji
        var predmetExists = await _context.Predmeti.AnyAsync(p => p.PredmetId == dto.PredmetId);
        if (!predmetExists)
            return BadRequest(new { message = "PredmetId ne postoji." });

        // Spreči duplikat (isti student + isti predmet)
        var duplicate = await _context.PolozeniPredmeti
            .AnyAsync(x => x.StudentId == dto.StudentId && x.PredmetId == dto.PredmetId);

        if (duplicate)
            return BadRequest(new { message = "Ovaj student već ima evidentiran položen ovaj predmet." });

        var entity = new PolozeniPredmet
        {
            StudentId = dto.StudentId,
            PredmetId = dto.PredmetId,
            Ocena = dto.Ocena,
            DatumPolaganja = dto.DatumPolaganja
        };

        _context.PolozeniPredmeti.Add(entity);
        await _context.SaveChangesAsync();

        // Vrati read DTO (sa join poljima)
        var created = await _context.PolozeniPredmeti
            .Where(x => x.PolozeniPredmetId == entity.PolozeniPredmetId)
            .Select(x => new PolozeniPredmetReadDto
            {
                PolozeniPredmetId = x.PolozeniPredmetId,
                StudentId = x.StudentId,
                StudentIme = x.Student.Ime,
                StudentPrezime = x.Student.Prezime,
                BrojIndeksa = x.Student.BrojIndeksa,
                PredmetId = x.PredmetId,
                PredmetNaziv = x.Predmet.Naziv,
                PredmetEspb = x.Predmet.Espb,
                Ocena = x.Ocena,
                DatumPolaganja = x.DatumPolaganja
            })
            .FirstAsync();

        return CreatedAtAction(nameof(GetById), new { id = created.PolozeniPredmetId }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PolozeniPredmetUpdateDto dto)
    {
        var entity = await _context.PolozeniPredmeti.FirstOrDefaultAsync(x => x.PolozeniPredmetId == id);
        if (entity == null)
            return NotFound(new { message = "Položeni predmet nije pronađen." });

        // Provera da student/predmet postoje
        var studentExists = await _context.Studenti.AnyAsync(s => s.StudentId == dto.StudentId);
        if (!studentExists)
            return BadRequest(new { message = "StudentId ne postoji." });

        var predmetExists = await _context.Predmeti.AnyAsync(p => p.PredmetId == dto.PredmetId);
        if (!predmetExists)
            return BadRequest(new { message = "PredmetId ne postoji." });

        // Ako menjaš kombinaciju student+predmet, proveri duplikat (izuzmi trenutni zapis)
        var duplicate = await _context.PolozeniPredmeti.AnyAsync(x =>
            x.PolozeniPredmetId != id &&
            x.StudentId == dto.StudentId &&
            x.PredmetId == dto.PredmetId);

        if (duplicate)
            return BadRequest(new { message = "Već postoji položen predmet za ovog studenta i predmet." });

        entity.StudentId = dto.StudentId;
        entity.PredmetId = dto.PredmetId;
        entity.Ocena = dto.Ocena;
        entity.DatumPolaganja = dto.DatumPolaganja;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.PolozeniPredmeti.FirstOrDefaultAsync(x => x.PolozeniPredmetId == id);
        if (entity == null)
            return NotFound(new { message = "Položeni predmet nije pronađen." });

        _context.PolozeniPredmeti.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
