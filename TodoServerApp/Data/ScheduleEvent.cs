using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class ScheduleEvent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название события")]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Location { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        public int TimeSlotId { get; set; }
        public TimeSlot? TimeSlot { get; set; }

        public string Category { get; set; } = "Учёба";
    }
}