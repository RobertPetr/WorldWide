using System.ComponentModel.DataAnnotations;
namespace WorldWide.Models
{
    public class ItineraryDay
    {
        [Key]
        public int DayId { get; set; }

        public int DayNumber { get; set; }

        public DateTime DayDate { get; set; }

        public string? Notes { get; set; }

        public int TripId { get; set; }

        public virtual Trip? Trip { get; set; }


    }
}
