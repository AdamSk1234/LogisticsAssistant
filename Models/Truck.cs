using System.ComponentModel.DataAnnotations;

namespace LogisticsAssistant.Models
{
    public class Truck
    {
        [Key]
        public int Id { get; set; }
        [Required (ErrorMessage = "Maksymalna prędkość jest wymagane")]
        public int Vmax { get; set; }
        [Required(ErrorMessage = "Czas przerwy jest wymagany")]
        public int BreakTime { get; set; }
        [Required(ErrorMessage = "Czas jazdy jest wymagany")]
        public int RoadTime { get; set; }
    }
}
