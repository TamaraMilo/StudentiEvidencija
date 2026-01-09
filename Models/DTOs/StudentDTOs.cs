using System.ComponentModel.DataAnnotations;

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



namespace Studenti_evidenciaja.DTO {
    public class StudentCreateDto
    {
        [Required, StringLength(100)]
        public string Ime { get; set; }

        [Required, StringLength(100)]
        public string Prezime { get; set; }

        [Required, StringLength(50)]
        public string BrojIndeksa { get; set; }

        [Range(1900, 2100)]
        public int GodinaUpisa { get; set; }
    }

    public class StudentUpdateDto : StudentCreateDto { }

    public class StudentReadDto
    {
        public int StudentId { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public string BrojIndeksa { get; set; }
        public int GodinaUpisa { get; set; }
    }
}