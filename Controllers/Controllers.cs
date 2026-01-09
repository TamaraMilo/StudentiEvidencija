// KONTROLER (Controller) u ASP.NET Core Web API:
//
// Kontroler je C# klasa koja prima HTTP zahteve (request) i vraća HTTP odgovore (response).
// Možeš da ga zamisliš kao “vrata” API-ja: svaka ruta koja postoji u API-ju
// vodi do neke metode (akcije) u kontroleru.
//
// Kontroler se koristi da:
// - definišeš URL rute (npr. /api/studenti)
// - povežeš HTTP metode (GET/POST/PUT/DELETE) sa metodama u kodu
// - primiš podatke iz zahteva (URL parametar, query string, JSON body)
// - pozoveš bazu/servise/logiku (npr. EF Core) i napraviš rezultat
// - vratiš status kod (200/201/400/401/404/409/204...) i JSON podatke
//
// Kako ASP.NET zna da je ovo kontroler:
// - ime se obično završava sa "Controller" (npr. StudentiController)
// - klasa obično nasleđuje ControllerBase (API) ili Controller (MVC)
// - često ima [ApiController] atribut koji uključuje bolji “API način rada”

// ENDPOINT:
//
// Endpoint je konkretna kombinacija:
// - HTTP metoda + ruta (URL)
// - npr. GET /api/studenti
// - npr. POST /api/auth/login
//
// U praksi, endpoint je obično JEDNA metoda u kontroleru koja ima atribut
// [HttpGet], [HttpPost], [HttpPut], [HttpDelete] i eventualno dodatnu rutu.
//
// Primer:
// [HttpGet("{id:int}")]
// public IActionResult GetById(int id) { ... }
//
// Ovo predstavlja endpoint:
// GET /api/studenti/5
//
// Dakle:
// - Kontroler = grupa logički povezanih endpoint-a (npr. svi endpoint-i za studente)
// - Endpoint = jedna operacija (jedan URL + jedna HTTP metoda)

// DETALJI O KONTROLERIMA (najbitnije stvari):
//
// 1) ROUTING (rutiranje)
// Kontroler obično ima osnovnu rutu:
// [Route("api/[controller]")]
// [controller] se automatski menja imenom kontrolera bez "Controller".
// Ako je klasa StudentiController -> ruta postaje /api/studenti
//
// Metode (akcije) dodaju nastavak rute:
// [HttpGet]              -> GET /api/studenti
// [HttpGet("{id:int}")]  -> GET /api/studenti/5
// [HttpPost]             -> POST /api/studenti
// [HttpPut("{id:int}")]  -> PUT /api/studenti/5
// [HttpDelete("{id:int}")]-> DELETE /api/studenti/5
//
// 2) MODEL BINDING (odakle dolaze podaci)
// ASP.NET automatski mapira delove request-a u parametre metode:
//
// - FromRoute (iz URL-a): /api/studenti/5  -> id
// - FromQuery (iz query string-a): ?studentId=1
// - FromBody (iz JSON body-ja): POST sa JSON objektom
//
// 3) POVRATNE VREDNOSTI (response)
// Kontroler vraća IActionResult/ActionResult<T> da bi mogao da vrati:
// - status kod (npr. 200 OK, 404 NotFound)
// - i po potrebi JSON telo (DTO)
//
// Primeri:
// return Ok(data);            // 200 + JSON
// return Created(...);        // 201 + JSON
// return NoContent();         // 204 bez tela
// return BadRequest(...);     // 400
// return Unauthorized(...);   // 401
// return NotFound(...);       // 404
// return Conflict(...);       // 409
//
// 4) [ApiController]
// [ApiController] daje API “ponašanje”:
// - automatsku validaciju (ModelState) i lepše greške
// - bolji binding parametara
//
// 5) AUTORIZACIJA
// Kontroleri i akcije se mogu zaštititi:
// [Authorize] -> mora token (ulogovan korisnik)
// [Authorize(Roles="Administrator")] -> mora biti u toj roli
// [AllowAnonymous] -> dozvoljeno i bez tokena
//
// 6) ORGANIZACIJA
// U praksi se obično pravi po jedan kontroler po resursu:
// - StudentiController (studenti CRUD)
// - PredmetiController (predmeti CRUD)
// - PolozeniPredmetiController (polozeni CRUD)
// - AuthController (register/login)
//
// Kontroler time “grupiše” sve endpoint-e koji imaju isti smisao i istu bazu podataka.
