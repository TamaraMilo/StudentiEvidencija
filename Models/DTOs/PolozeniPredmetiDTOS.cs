using System.ComponentModel.DataAnnotations;

namespace Studenti_evidenciaja.DTO {
    public class PolozeniPredmetCreateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int PredmetId { get; set; }

        // Ako želiš 5-10 umesto 6-10, promeni Range
        [Range(6, 10)]
        public byte Ocena { get; set; }

        [Required]
        public DateTime DatumPolaganja { get; set; }
    }

    public class PolozeniPredmetUpdateDto
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int PredmetId { get; set; }

        [Range(6, 10)]
        public byte Ocena { get; set; }

        [Required]
        public DateTime DatumPolaganja { get; set; }
    }

    public class PolozeniPredmetReadDto
    {
        public int PolozeniPredmetId { get; set; }

        public int StudentId { get; set; }
        public string StudentIme { get; set; }
        public string StudentPrezime { get; set; }
        public string BrojIndeksa { get; set; }

        public int PredmetId { get; set; }
        public string PredmetNaziv { get; set; }
        public int PredmetEspb { get; set; }

        public byte Ocena { get; set; }
        public DateTime DatumPolaganja { get; set; }
    }
}
