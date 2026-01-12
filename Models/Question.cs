using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AppSurvey.Models
{
    public class Question
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = null!;

        public int SurveyId { get; set; }

        [Required]
        public Survey Survey { get; set; } = null!;

        public ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}
