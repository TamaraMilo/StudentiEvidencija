using Microsoft.AspNetCore.Mvc;              // ControllerBase, IActionResult
using Microsoft.EntityFrameworkCore;         // EF Core (AnyAsync, FirstOrDefaultAsync...)
using Microsoft.IdentityModel.Tokens;        // SecurityKey, SigningCredentials
using Microsoft.AspNetCore.Identity;         // PasswordHasher (hashiranje lozinke)
using System.IdentityModel.Tokens.Jwt;       // Kreiranje JWT tokena
using System.Security.Claims;                // Claims (username, role...)
using System.ComponentModel.DataAnnotations; // [Required], [StringLength]
using System.Text;
using Studenti_evidenciaja.Data;                           // Encoding

[ApiController] // Kaže ASP.NET-u: ovo je API kontroler (auto validacija, bolji errori)
[Route("api/[controller]")] // Ruta: /api/auth (jer je ime controller-a AuthController)
public class AuthController : ControllerBase
{
    // DbContext nam treba da čitamo/pišemo korisnike iz baze
    private readonly ApplicationDbContext _context;

    // IConfiguration nam treba da čitamo Jwt podešavanja iz appsettings.json
    private readonly IConfiguration _config;

    // PasswordHasher pravi siguran hash lozinke (ne čuvamo plain tekst lozinku)
    // Pravljenje u kontroleru je “lagano” rešenje; u većem projektu bi išlo kroz DI.
    private readonly PasswordHasher<AppUser> _hasher = new();

    // Konstruktor: ASP.NET automatski ubacuje (DI) _context i _config
    public AuthController(ApplicationDbContext context, IConfiguration config)
    {
        _context = context;
        _config = config;
    }

    // DTO (request modeli) u istom fajlu, kako si tražila.
    // DTO služi da ne primaš direktno EF entitet iz request-a i da kontrolišeš validaciju.

    public class RegisterRequest
    {
        // Required: polje mora da dođe u request-u
        // StringLength: ograničenje dužine (da spreči gluposti i napade)
        [Required, StringLength(50, MinimumLength = 3)]
        public string Username { get; set; }

        // MinimumLength = 6: “lagano” pravilo za lozinku
        [Required, StringLength(100, MinimumLength = 6)]
        public string Password { get; set; }

        // Role je opcionalan. U realnoj aplikaciji je bolje da ga uopšte ne primaš
        // da se neko ne registruje kao Admin.
        // Nullable enum: ako se ne pošalje, možeš setovati default u kodu
        public UserRole? Role { get; set; }
    }

    // POST: /api/auth/register
    // Kreira novog korisnika u bazi
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest dto)
    {
        // Ako DTO ne prođe validaciju (Required/StringLength...), vraća 400 sa detaljima
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        // Trim uklanja razmake (da “ana” i “ ana ” ne budu različiti korisnici)
        var username = dto.Username.Trim();

        // Proveri da li username već postoji (da bude unique)
        var exists = await _context.AppUsers.AnyAsync(u => u.Username == username);
        if (exists)
            return Conflict(new { message = "Username već postoji." }); // 409 Conflict

        // Najbezbednije: registracija uvek pravi User.
        // Ali ako želiš i Admin, ovde bar ograničavamo na dve vrednosti.
        // Ako Role nije poslata, postavljamo podrazumevanu vrednost
       var role = dto.Role ?? UserRole.Profesor;

        // (Opcionalno) zaštita da ne dođe “nepostojeća” enum vrednost
        if (!Enum.IsDefined(typeof(UserRole), role))
            return BadRequest(new { message = "Neispravna role vrednost." });


        // Kreiramo korisnika (entitet koji ide u bazu)
        var user = new AppUser
        {
            Username = username,
            Role = UserRole.Profesor // default rola
        };

        // Hash lozinke:
        // - u bazi čuvamo PasswordHash, ne čuvamo Password
        // - hash je jednosmeran (ne možeš vratiti original), što je poenta
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);

        // Upis u bazu
        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync();

        // Vraćamo osnovne informacije (NE vraćamo hash lozinke)
        return Created("", new { user.AppUserId, user.Username, user.Role });
    }

    // POST: /api/auth/login
    // Proverava kredencijale i vraća JWT token
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest dto)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var username = dto.Username.Trim();

        // Tražimo korisnika u bazi
        var user = await _context.AppUsers.FirstOrDefaultAsync(u => u.Username == username);
        if (user == null)
            return Unauthorized(new { message = "Pogrešni kredencijali." }); // 401

        // Proveravamo lozinku:
        // Hasher upoređuje hash iz baze sa hashom koji bi se dobio iz unete lozinke
        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verify == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Pogrešni kredencijali." });

        // Ako je sve OK, pravimo JWT token
        var token = CreateJwt(user);

        // Vraćamo token klijentu
        return Ok(new
        {
            access_token = token,
            token_type = "Bearer",
            username = user.Username,
            role = user.Role
        });
    }

    // Privatna metoda: pravi JWT token
    private string CreateJwt(AppUser user)
    {
        // Čitamo podešavanja iz appsettings.json
        var jwt = _config.GetSection("Jwt");
        var key = jwt["Key"];
        var issuer = jwt["Issuer"];
        var audience = jwt["Audience"];
        var expiryMinutes = int.Parse(jwt["ExpiryMinutes"] ?? "120");

        // Claims = informacije u tokenu (ko si + koja prava imaš)
        // Name i Role su najčešći jer ASP.NET to koristi za [Authorize] i Roles.
        var claims = new List<Claim>
        {
            // Sub (subject) - ko je korisnik
            new Claim(JwtRegisteredClaimNames.Sub, user.Username),

            // Name - ASP.NET ga mapira u User.Identity.Name
            new Claim(ClaimTypes.Name, user.Username),

            // Role - koristi se za [Authorize(Roles="Admin")]
            new Claim(ClaimTypes.Role, user.Role.ToString()),

            // Jti - jedinstveni ID tokena (korisno za logove, eventualno blacklist)
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        // Simetrični ključ: isti tajni key potpisuje i proverava token
        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        // Algoritam potpisa (HMAC SHA256 je standardan i OK za “lagano” rešenje)
        var creds = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

        // Kreiramo token sa issuer/audience/claims/exp/potpisom
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
            signingCredentials: creds
        );

        // Serijalizujemo token u string da može da se vrati klijentu
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
