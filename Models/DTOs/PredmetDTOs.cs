using System.ComponentModel.DataAnnotations;

namespace Studenti_evidenciaja.DTO {
    public class PredmetCreateDto
    {
        [Required, StringLength(200)]
        public string Naziv { get; set; }

        [Range(0, 60)]
        public int Espb { get; set; }
    }

    public class PredmetUpdateDto
    {
        [Required, StringLength(200)]
        public string Naziv { get; set; }

        [Range(0, 60)]
        public int Espb { get; set; }
    }

    public class PredmetReadDto
    {
        public int PredmetId { get; set; }
        public string Naziv { get; set; }
        public int Espb { get; set; }
    }
}
