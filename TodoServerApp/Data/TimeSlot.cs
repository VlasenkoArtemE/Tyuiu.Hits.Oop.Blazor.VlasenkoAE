using System.ComponentModel.DataAnnotations;

namespace TodoServerApp.Data
{
    public class TimeSlot
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Укажите название слота (например, 1 пара)")]
        public string Name { get; set; } = string.Empty;

        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        public TimeSpan Duration => EndTime - StartTime;

        public bool OverlapsWith(TimeSlot other)
        {
            return StartTime < other.EndTime && EndTime > other.StartTime;
        }

        public override string ToString() => $"{Name} ({StartTime:hh\\:mm} - {EndTime:hh\\:mm})";
    }
}