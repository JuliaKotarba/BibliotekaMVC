using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AppSurvey.Models
{
    public class AppSurveyContext : IdentityDbContext<User>
    {
        public AppSurveyContext(DbContextOptions<AppSurveyContext> options)
            : base(options)
        {
        }

        public DbSet<Survey> Surveys { get; set; } = null!;
        public DbSet<Question> Questions { get; set; } = null!;
        public DbSet<Answer> Answers { get; set; } = null!;
    }
}
