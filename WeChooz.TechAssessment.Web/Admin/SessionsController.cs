using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Data;
using WeChooz.TechAssessment.Data.Entities;
using WeChooz.TechAssessment.Data.Enums;
using WeChooz.TechAssessment.Web.Admin.Dtos;
using WeChooz.TechAssessment.Web.ApiResponse;

namespace WeChooz.TechAssessment.Web.Admin
{
    [ApiController]
    [Route("_api/admin/sessions")]
    public class SessionsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SessionsController(AppDbContext context) 
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> GetSessions()
        {
            var result = await _context.Sessions
            .Join(_context.Courses,
                s => s.CoursId,
                c => c.Id,
                (s, c) => new
                {
                    sessionId = s.Id,
                    SessionDate = s.Date,
                    Delivrance = s.Delivrance,
                    CoursNom = c.Nom,
                    Chapo = c.Chapo,
                    Cible = c.Cible,
                    Capacite = c.Capacite,
                    Participants = s.Participants.Select(p => $"{p.Nom.ToUpper()} {p.Prenom.ToLower()}").ToList(),
                    FormateurId = c.FormateurId
                }
            )
            .Join(_context.Formateurs,
                sc => sc.FormateurId,
                f => f.Id,
                (sc, f) => new SessionDetailRequestDto
                {
                    SessionId = sc.sessionId,
                    Date = sc.SessionDate,
                    CoursName = sc.CoursNom,
                    Chapo = sc.Chapo,
                    Capacite = sc.Capacite,
                    Cible = sc.Cible,
                    Delivrance = sc.Delivrance,
                    Formateur = $"{f.Nom.ToUpper()} {f.Prenom.ToLower()}",
                    Participants = sc.Participants
                }
            )
            .AsNoTracking()
            .ToListAsync();

            return Ok(new ApiResponse<List<SessionDetailRequestDto>>(result ?? []));
        }

        [HttpGet]
        [Route("{sessionId}")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> GetSessionById(int sessionId)
        {
            var result = await _context.Sessions
                .Join(_context.Courses,
                    s => s.CoursId,
                    c => c.Id,
                    (s, c) => new
                    {
                        sessionId = s.Id,
                        SessionDate = s.Date,
                        Delivrance = s.Delivrance,
                        CoursNom = c.Nom,
                        Chapo = c.Chapo,
                        Cible = c.Cible,
                        Capacite = c.Capacite,
                        Participants = s.Participants.Select(p => $"{p.Nom.ToUpper()} {p.Prenom.ToLower()}").ToList(),
                        FormateurId = c.FormateurId
                    }
                )
                .Join(_context.Formateurs,
                    sc => sc.FormateurId,
                    f => f.Id,
                    (sc, f) => new SessionDetailRequestDto
                    {
                        SessionId = sc.sessionId,
                        Date = sc.SessionDate,
                        CoursName = sc.CoursNom,
                        Chapo = sc.Chapo,
                        Capacite = sc.Capacite,
                        Cible = sc.Cible,
                        Delivrance = sc.Delivrance,
                        Formateur = $"{f.Nom.ToUpper()} {f.Prenom.ToLower()}",
                        Participants = sc.Participants
                    }
                )
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.SessionId == sessionId);

            if (result is null)
            {
                return NotFound(new ApiResponse<SessionDetailRequestDto>("Session not found"));
            }

            return Ok(new ApiResponse<SessionDetailRequestDto>(result));
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> AddSession([FromBody] SessionCreateDto dto)
        {
            if (dto is null)
            {
                return BadRequest(new ApiResponse<Session>("Argument null expception"));
            }

            var newSession = new Session
            {
                CoursId = dto.CoursId,
                Date = dto.Date,
                Delivrance = dto.Delivrance
            };

            _context.Sessions.Add(newSession);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSessionById), new { sessionId = newSession.Id }, newSession);
        }

        [HttpPatch]
        [Route("{sessionId}/participant/add")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> AddParticipantToSession([FromRoute] int sessionId, [FromBody] int participantId)
        {

            var session = _context.Sessions
                .Include(s => s.Cours)
                .Include(s => s.Participants)
                .FirstOrDefault(s => s.Id == sessionId);

            if (session is null)
            {
                return NotFound(new ApiResponse<Session>("Session not found"));
            }

            if (session.Participants.Count + 1 <= session.Cours.Capacite)
            {
                var participant = _context.Participants.FirstOrDefault(p => p.Id == participantId);
                if (participant is null)
                {
                    return NotFound(new ApiResponse<Participant>("Participant not found"));
                }
                session.Participants.Add(participant);
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest(new ApiResponse<Session>("Session capacity exceeded"));
            }


            var sessionDTo = new SessionRequestDto
            {
                SessionId = session.Id,
                Date = session.Date,
                Delivrance = session.Delivrance,
                CoursId = session.CoursId,
                Participants = session.Participants.Select(p => $"{p.Nom.ToUpper()} {p.Prenom.ToLower()} - {p.Entreprise}").ToArray()
            };

            return Ok(sessionDTo);
        }

    }
}
