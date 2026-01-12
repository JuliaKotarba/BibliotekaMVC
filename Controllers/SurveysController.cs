using AppSurvey.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppSurvey.Controllers
{
    [Authorize] // tylko zalogowani dla admina
    public class SurveysController : Controller
    {
        private readonly AppSurveyContext _context;

        public SurveysController(AppSurveyContext context)
        {
            _context = context;
        }

        // =====================================================
        // LISTA ANKIET – dostępna dla wszystkich
        // =====================================================
        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var surveys = await _context.Surveys.ToListAsync();
            return View(surveys);
        }

        // =====================================================
        // TWORZENIE ANKIETY – tylko dla Admina
        // =====================================================
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Survey survey)
        {
            if (ModelState.IsValid)
            {
                _context.Surveys.Add(survey);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(survey);
        }

        // =====================================================
        // SZCZEGÓŁY ANKIETY – dostępne dla wszystkich
        // =====================================================
        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();
            return View(survey);
        }

        // =====================================================
        // USUWANIE ANKIETY – tylko Admin
        // =====================================================
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var survey = await _context.Surveys.FindAsync(id);
            if (survey != null)
            {
                _context.Surveys.Remove(survey);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // =====================================================
        // WYPEŁNIANIE ANKIETY – dostępne dla wszystkich
        // =====================================================

        // GET – formularz wypełniania ankiety
        [AllowAnonymous]
        public async Task<IActionResult> Fill(int id)
        {
            var survey = await _context.Surveys
                .Include(s => s.Questions)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (survey == null) return NotFound();
            return View(survey);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Fill(int surveyId, Dictionary<int, string> responses)
        {
            var userId = User.Identity.IsAuthenticated ? User.Identity.Name : null;

            foreach (var r in responses)
            {
                // Tworzymy Answer tylko jeśli tekst nie jest pusty
                if (!string.IsNullOrWhiteSpace(r.Value))
                {
                    _context.Answers.Add(new Answer
                    {
                        QuestionId = r.Key,
                        Text = r.Value,
                        UserId = userId,
                    });
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = surveyId });
        }

    }
}
