using System.Text.Json.Serialization;

namespace Studenti_evidenciaja.Models {
    public class PolozeniPredmet
    {
        public int PolozeniPredmetId { get; set; }

        public int StudentId { get; set; }
        [JsonIgnore]

        public Student Student { get; set; }

        public int PredmetId { get; set; }
        [JsonIgnore]
        public Predmet Predmet { get; set; }

        public byte Ocena { get; set; }
        public DateTime DatumPolaganja { get; set; }
    }
}
