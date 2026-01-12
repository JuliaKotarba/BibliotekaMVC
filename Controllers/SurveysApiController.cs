using AppSurvey.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;


[Route("api/[controller]")]
[ApiController]
public class SurveysApiController : ControllerBase
{
    private readonly AppSurveyContext _context;

    public SurveysApiController(AppSurveyContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IEnumerable<Survey>> Get() => await _context.Surveys.Include(s => s.Questions).ToListAsync();

    [HttpPost]
    public async Task<IActionResult> Post(Survey survey)
    {
        _context.Surveys.Add(survey);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = survey.Id }, survey);
    }
}
