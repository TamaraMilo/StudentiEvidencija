using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Studenti_evidenciaja.Data;
using Studenti_evidenciaja.Models;
using Studenti_evidenciaja.DTO;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StudentiController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public StudentiController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentReadDto>>> GetAll()
    {
        IQueryable<Student> query = _context.Studenti.AsNoTracking();

        var items = await query
            .OrderBy(s => s.Prezime)
            .ThenBy(s => s.Ime)
            .Select(s => new StudentReadDto
            {
                StudentId = s.StudentId,
                Ime = s.Ime,
                Prezime = s.Prezime,
                BrojIndeksa = s.BrojIndeksa,
                GodinaUpisa = s.GodinaUpisa
            })
            .ToListAsync();

        return Ok(items);
    }

    [Authorize(Roles = "Profesor")]
    [HttpGet("{id}")]
    public async Task<ActionResult<StudentReadDto>> GetById(int id)
    {
        var item = await _context.Studenti
            .Where(s => s.StudentId == id)
            .Select(s => new StudentReadDto
            {
                StudentId = s.StudentId,
                Ime = s.Ime,
                Prezime = s.Prezime,
                BrojIndeksa = s.BrojIndeksa,
                GodinaUpisa = s.GodinaUpisa
            })
            .FirstOrDefaultAsync();

        if (item == null)
            return NotFound(new { message = "Student nije pronađen." });

        return Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<StudentReadDto>> Create([FromBody] StudentCreateDto dto)
    {
        var brojIndeksa = dto.BrojIndeksa;

        var exists = await _context.Studenti
                .AnyAsync(s => s.BrojIndeksa == brojIndeksa);

        if (exists)
            return BadRequest(new { message = "Broj indeksa već postoji." });

        var entity = new Student
        {
            Ime = dto.Ime,
            Prezime = dto.Prezime,
            BrojIndeksa = brojIndeksa,
            GodinaUpisa = dto.GodinaUpisa,
        };

        _context.Studenti.Add(entity);
        await _context.SaveChangesAsync();

        var result = new StudentReadDto
        {
            StudentId = entity.StudentId,
            Ime = entity.Ime,
            Prezime = entity.Prezime,
            BrojIndeksa = entity.BrojIndeksa,
            GodinaUpisa = entity.GodinaUpisa
        };

        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] StudentUpdateDto dto)
    {
        var entity = await _context.Studenti
            .FirstOrDefaultAsync(s => s.StudentId == id);

        if (entity == null)
            return NotFound(new { message = "Student nije pronađen." });

        var brojIndeksa = dto.BrojIndeksa;

        var duplicate = await _context.Studenti.AnyAsync(s =>
            s.StudentId != id && s.BrojIndeksa == brojIndeksa);

        if (duplicate)
            return BadRequest(new { message = "Broj indeksa već postoji kod drugog studenta." });

        entity.Ime = dto.Ime;
        entity.Prezime = dto.Prezime;
        entity.BrojIndeksa = brojIndeksa;
        entity.GodinaUpisa = dto.GodinaUpisa;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _context.Studenti
            .FirstOrDefaultAsync(s => s.StudentId == id);
            
        if (entity == null)
            return NotFound(new { message = "Student nije pronađen." });

        // Ako postoje PolozeniPredmeti, Restrict brisanje će puknuti. Vraćamo 409.
        var hasRefs = await _context.PolozeniPredmeti.AnyAsync(pp => pp.StudentId == id);
        if (hasRefs)
            return Conflict(new { message = "Ne može brisanje: student ima evidentirane položene predmete." });

        _context.Studenti.Remove(entity);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // ---------------------------
    // DODATNO (korisno u praksi)
    // ---------------------------

    // GET: api/studenti/5/polozeni
    [HttpGet("{id}/polozeni")]
    public async Task<ActionResult<IEnumerable<PolozeniPredmetReadDto>>> GetPolozeni(int id)
    {
        var studentExists = await _context.Studenti.AnyAsync(s => s.StudentId == id);
        if (!studentExists)
            return NotFound(new { message = "Student nije pronađen." });

        var items = await _context.PolozeniPredmeti
            .Where(x => x.StudentId == id)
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

    // (prosek + ukupno ESPB + broj polozenih)
    [HttpGet("{id}/statistika")]
    public async Task<ActionResult> GetStatistika(int id)
    {
        var studentExists = await _context.Studenti.AnyAsync(s => s.StudentId == id);
        if (!studentExists)
            return NotFound(new { message = "Student nije pronađen." });

        var data = await _context.PolozeniPredmeti
            .Where(pp => pp.StudentId == id)
            .Select(pp => new
            {
                pp.Ocena,
                Espb = pp.Predmet.Espb
            })
            .ToListAsync();

        if (data.Count == 0)
        {
            return Ok(new
            {
                studentId = id,
                brojPolozenih = 0,
                ukupnoEspb = 0,
                prosek = (double?)null
            });
        }

        var broj = data.Count;
        var ukupnoEspb = data.Sum(x => x.Espb);
        var prosek = data.Average(x => (double)x.Ocena);

        return Ok(new
        {
            studentId = id,
            brojPolozenih = broj,
            ukupnoEspb,
            prosek
        });
    }
}
