// MODELI (Models) u ASP.NET Core / EF Core:
//
// “Model” je klasa koja predstavlja podatke i strukturu onoga što aplikacija radi.
// U praksi, modeli su tvoje osnovne “poslovne” klase: Student, Predmet, PolozeniPredmet, AppUser.
//
// Za šta se modeli koriste?
// 1) Kao opis podataka u aplikaciji:
//    - Model kaže koja polja postoje (npr. Ime, Prezime, BrojIndeksa...).
//    - Model opisuje “šta je” jedan Student ili jedan Predmet.
//
// 2) Kao mapiranje na bazu (kada koristiš EF Core):
//    - EF Core iz modela pravi tabele u bazi (migracije).
//    - Svojstva modela postaju kolone u tabeli.
//    - Kolekcije i reference (navigaciona polja) opisuju relacije između tabela.
//
// Primer:
// public class Student { public int StudentId {get;set;} public string Ime {get;set;} ... }
// -> EF napravi tabelu Studenti sa kolonama StudentId, Ime, ...
//
// 3) Za relacije (veze) između podataka:
//    - Student ima više PolozeniPredmeti (1:N)
//    - Predmet ima više PolozeniPredmeti (1:N)
//    - PolozeniPredmet “spaja” Student i Predmet (i dodaje Ocena, DatumPolaganja)
//
// Zašto su relacije bitne?
// - Omogućavaju da vidiš kako su tabele povezane i da upitaš povezane podatke.
//
// 4) Kao “izvor istine” za strukturu domena:
//    - Modeli predstavljaju realne entitete iz tvog sistema.
//    - Npr. Student je stvaran pojam, Predmet je stvaran pojam, PolozeniPredmet je evidencija.
//
// Bitno razlikovanje: Model vs DTO
// - Model (entitet) je “unutrašnja” klasa sistema i često je direktno vezana za bazu.
// - DTO je klasa za prenos podataka preko API-ja (što klijent šalje i dobija).
//   DTO obično sadrži samo deo polja i služi za kontrolu i bezbednost.
//
// Konkretno u tvojoj aplikaciji:
// - Student, Predmet, PolozeniPredmet su modeli domena (glavni podaci).
// - AppUser je model za autentikaciju (korisnik koji se loguje).
//
// Zašto se modeli često nalaze u folderu "Models"?
// - Da bi projekat bio organizovan: tu stoje osnovne klase koje opisuju podatke.
// - Kontroleri koriste modele (preko EF) ili DTO-ove (preko API).
