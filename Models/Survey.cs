using System.ComponentModel.DataAnnotations;

namespace AppSurvey.Models
{
    public class Survey
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public List<Question> Questions { get; set; } = new();
    }
}
