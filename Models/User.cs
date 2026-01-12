using Microsoft.AspNetCore.Identity;

namespace AppSurvey.Models
{
    public class User : IdentityUser
    {
        // Nie dodajemy własnej właściwości Role!
        // Identity będzie zarządzać rolami w tle.
    }
}
