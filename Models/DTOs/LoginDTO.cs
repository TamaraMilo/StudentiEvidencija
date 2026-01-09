// DTO (request modeli) u istom fajlu, kako si tražila.
// DTO služi da ne primaš direktno EF entitet iz request-a i da kontrolišeš validaciju.
using System.ComponentModel.DataAnnotations;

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

public class LoginRequest
{
    [Required]
    public string Username { get; set; }

    [Required]
    public string Password { get; set; }
}


// DTO (Data Transfer Object) = “objekat za prenos podataka”.
//
// Šta je DTO?
// - To je posebna klasa koju koristiš samo za komunikaciju (ulaz/izlaz) preko API-ja.
// - DTO nije isto što i tvoj EF entitet (npr. AppUser, Student, Predmet).
//
// Zašto se koristi DTO?
// 1) Bezbednost:
//    - Ne želiš da klijent ikada šalje ili dobija sve iz entiteta.
//    - Primer: AppUser ima PasswordHash i to nikad ne sme da se vrati u response.
//    - DTO ti omogućava da eksplicitno izabereš koja polja su dozvoljena.
//
// 2) Kontrola onoga što API prihvata:
//    - DTO definiše tačno šta sme da dođe u request-u.
//    - Ako koristiš entitet direktno, klijent može da pokuša da pošalje polja koja ne želiš
//      (npr. Role, CreatedAt, Id...), pa to postane sigurnosni problem ili bag.
//
// 3) Validacija:
//    - Na DTO staviš [Required], [StringLength], [Range] itd.
//    - Tako dobiješ automatski 400 Bad Request ako podaci nisu validni.
//    - Entiteti često nemaju istu validaciju kao API ulaz.
//
// 4) Odvajanje API-ja od baze:
//    - Entiteti se menjaju kada menjaš bazu/model.
//    - DTO može da ostane stabilan ili da se menja nezavisno.
//    - To sprečava da promene u bazi “razbiju” klijente.
//
// 5) Performanse i “čist” response:
//    - DTO ti omogućava da vratiš samo ono što treba (manje podataka preko mreže).
//    - Posebno važno kada entitet ima navigacione kolekcije (relacije) koje ne želiš da šalješ.
//
// U praksi:
// - “Create/Update DTO” (ulaz): sadrži samo polja koja korisnik sme da pošalje.
// - “Read DTO” (izlaz): sadrži samo polja koja želiš da vratiš klijentu.
