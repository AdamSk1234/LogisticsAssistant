using System.ComponentModel.DataAnnotations;

namespace LogisticsAssistant.Models
{
    public class TripPlan
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage = "Ciezarowka musi miec id")]
        public int TruckId { get; set; }
        [Required(ErrorMessage = "Data rozpoczecia jest wymagana")]
        public DateTime TripStart { get; set; }
        [Required(ErrorMessage = "Data zakonczenia jest wymagana")]
        public DateTime TripEnd { get; set; }
        [Required(ErrorMessage = "Data utworzenia jest wymagana")]
        public DateTime Created { get; set; }
        [Required(ErrorMessage = "Opis jest wymagany")]
        public string Description { get; set; }
        [Required(ErrorMessage = "Dystans jest wymagany")]
        public int Distance { get; set; }

    }
}
