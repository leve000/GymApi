namespace GymApi.Models.DTOs
{
    public class UpdateLessonsDto
    {
        public string Name { get; set; }
        public string Trainer { get; set; }
        public int DurationMinutes { get; set; }
        public int Level { get; set; }
    }
}
