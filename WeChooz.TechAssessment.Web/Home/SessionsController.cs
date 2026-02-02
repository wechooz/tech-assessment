using Westwind.AspNetCore.Markdown;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WeChooz.TechAssessment.Data;
using WeChooz.TechAssessment.Data.Entities;
using WeChooz.TechAssessment.Web.ApiResponse;
using WeChooz.TechAssessment.Web.Extensions;
using WeChooz.TechAssessment.Web.Home.Dtos;

namespace WeChooz.TechAssessment.Web.Home
{
    [ApiController]
    [Route("_api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SessionsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        public async Task<IActionResult> GetSessions([FromQuery] string? cible,
                                                     [FromQuery] string? delivrance,
                                                     [FromQuery] DateOnly? dtBefore,
                                                     [FromQuery] DateOnly? dtAfter,
                                                     [FromQuery] DateOnly? date1,
                                                     [FromQuery] DateOnly? date2)
        {

            Expression<Func<SessionsRequestDto, bool>> predicate = s => true;

            if (!string.IsNullOrEmpty(cible))
                predicate = predicate.And(s => s.Cible.ToLower().Equals(cible));

            if (!string.IsNullOrEmpty(delivrance))
                predicate = predicate.And(s => s.Delivrance.ToLower().Equals(delivrance));

            // Les dates transmises par le front sont de type yyyy/mm/dd
            if (dtBefore is not null)
            {
                predicate = predicate.And(s => DateOnly.FromDateTime(s.DateSession) < dtBefore);
            }
            else if (dtAfter is not null)
            {
                predicate = predicate.And(s => DateOnly.FromDateTime(s.DateSession) > dtAfter);
            }
            else
            {
                if (date1 is not null && date2 is not null && (date1 < date2))
                {
                    predicate = predicate.And(s => date1 <= DateOnly.FromDateTime(s.DateSession) && DateOnly.FromDateTime(s.DateSession) <= date2);
                }
            }

            var query = _context.Sessions
                .Join(_context.Courses,
                    s => s.CoursId,
                    c => c.Id,
                    (s, c) => new {
                        SessionId = s.Id,
                        Date = s.Date,
                        Delivrance = s.Delivrance,
                        NbParticipants = s.Participants.Count,
                        CoursId = c.Id,
                        CoursNom = c.Nom,
                        CoursChapo = c.Chapo,
                        CoursCible = c.Cible,
                        CoursDuree = c.Duree,
                        NbPlacesRestantes = (c.Capacite - s.Participants.Count),
                        FormateurId = c.FormateurId
                    }
                )
                .Join(_context.Formateurs,
                    sc => sc.FormateurId,
                    f => f.Id,
                    (sc, f) => new SessionsRequestDto
                    {
                        SessionId = sc.SessionId,
                        CoursId = sc.CoursId,
                        CoursName = sc.CoursNom,
                        Chapo = sc.CoursChapo,
                        Cible = sc.CoursCible,
                        DateSession = sc.Date.Date,
                        DureeCours = sc.CoursDuree,
                        Delivrance = sc.Delivrance,
                        NbPlacesRestantes = sc.NbPlacesRestantes,
                        Formateur = $"{f.Nom.ToUpper()} {f.Prenom.ToLower()}"
                    }
                )
                .AsQueryable();

            var result = query.Where(predicate).AsNoTracking().ToList();

            return Ok(new ApiResponse<List<SessionsRequestDto>>(result));
        }

        [HttpGet]
        [Route("{sessionId}")]
        public async Task<IActionResult> GetSessionDetails(int sessionId)
        {
            var session = await _context.Sessions
                .Include(s => s.Participants)
                .Include(s => s.Cours)
                .ThenInclude(c => c.Formateur)
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == sessionId);

            if (session is null)
            {
                return NotFound(new ApiResponse<Session>("Session not found"));
            }

            var result = new SessionDetailsDto
            {
                SessionId = session.Id,
                CoursId = session.Cours.Id,
                CoursName = session.Cours.Nom,
                Chapo = session.Cours.Chapo,
                Cible = session.Cours.Cible,
                Description = Markdown.Parse(session.Cours.Description),
                DateSession = session.Date.Date,
                DureeCours = session.Cours.Duree,
                Delivrance = session.Delivrance,
                NbPlacesRestantes = (session.Cours.Capacite - session.Participants.Count),
                Formateur = $"{session.Cours.Formateur.Nom.ToUpper()} {session.Cours.Formateur.Prenom.ToLower()}"
            };

            return Ok(new ApiResponse<SessionDetailsDto>(result));
        }
    }
}
