using System.Text.Json.Serialization;

namespace Studenti_evidenciaja.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string Ime { get; set; }
        public string Prezime { get;  set; }
        public string BrojIndeksa { get; set; }
        public int GodinaUpisa { get; set; }

        [JsonIgnore]

        public ICollection<PolozeniPredmet> PolozeniPredmeti { get; set; }

    }
}