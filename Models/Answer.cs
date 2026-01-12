using System.ComponentModel.DataAnnotations;

namespace AppSurvey.Models
{
    public class Answer
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = null!;

        public int QuestionId { get; set; }

        [Required]
        public Question Question { get; set; } = null!;

        public string? UserId { get; set; } // teraz może być null
        public User? User { get; set; }     // teraz może być null
    }
}