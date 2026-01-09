using System.Text.Json.Serialization;

namespace Studenti_evidenciaja.Models
{
    public class Predmet
    {
        public int PredmetId { get; set; }
        public string Naziv { get; set; }
        public int Espb { get; set; }
        [JsonIgnore]
        public ICollection<PolozeniPredmet> PolozeniPredmeti { get; set; }
    }
}