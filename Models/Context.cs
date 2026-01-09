using Microsoft.EntityFrameworkCore;           // EF Core: DbContext, DbSet, ModelBuilder
using Studenti_evidenciaja.Models; 

namespace Studenti_evidenciaja.Data
{
    // DbContext je “glavna klasa” EF Core-a:
    // preko nje aplikacija komunicira sa bazom (čitanje/pisanje).
    public class ApplicationDbContext : DbContext
    {
        // DbContextOptions sadrži konfiguraciju baze (provider, connection string itd.).
        // ASP.NET automatski prosleđuje options kroz Dependency Injection.
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
            // Obično je prazno jer EF koristi options iz konfiguracije.
        }

        // DbSet predstavlja tabelu u bazi za dati entitet.
        public DbSet<Student> Studenti { get; set; }             // tabela Studenti
        public DbSet<Predmet> Predmeti { get; set; }             // tabela Predmeti
        public DbSet<AppUser> AppUsers { get; set; }             // tabela AppUsers (korisnici za login)
        public DbSet<PolozeniPredmet> PolozeniPredmeti { get; set; } // tabela PolozeniPredmeti

        // OnModelCreating služi za precizno mapiranje i pravila u bazi (Fluent API).
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Poziva osnovnu konfiguraciju iz DbContext-a (standardno se ostavlja).
            base.OnModelCreating(modelBuilder);

            // Podešavanje polja Role:
            // Role je enum u kodu, ali se čuva kao string u bazi radi čitljivosti.
            modelBuilder.Entity<AppUser>()
                .Property(x => x.Role)
                .HasConversion<string>()     // enum <-> string konverzija u bazi
                .HasMaxLength(20);           // maksimalna dužina string kolone

            // Unique indeks na Username:
            // osigurava da ne mogu postojati dva korisnika sa istim username-om.
            modelBuilder.Entity<AppUser>()
                .HasIndex(x => x.Username)
                .IsUnique();

            // Relacija PolozeniPredmet -> Student:
            // svaki PolozeniPredmet pripada jednom Studentu,
            // a Student može imati više PolozeniPredmeti.
            modelBuilder.Entity<PolozeniPredmet>()
                .HasOne(pp => pp.Student)                 // PolozeniPredmet ima jednog studenta
                .WithMany(s => s.PolozeniPredmeti)        // Student ima više položenih predmeta
                .HasForeignKey(pp => pp.StudentId);       // StudentId je strani ključ

            // Relacija PolozeniPredmet -> Predmet:
            // svaki PolozeniPredmet se odnosi na jedan Predmet,
            // a Predmet može biti položen od više studenata (više zapisa).
            modelBuilder.Entity<PolozeniPredmet>()
                .HasOne(pp => pp.Predmet)                 // PolozeniPredmet ima jedan predmet
                .WithMany(p => p.PolozeniPredmeti)        // Predmet ima više položenih zapisa
                .HasForeignKey(pp => pp.PredmetId);       // PredmetId je strani ključ
        }
    }
}
