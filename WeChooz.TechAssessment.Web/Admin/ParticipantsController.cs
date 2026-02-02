using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeChooz.TechAssessment.Data;
using WeChooz.TechAssessment.Data.Entities;
using WeChooz.TechAssessment.Web.Admin.Dtos;
using WeChooz.TechAssessment.Web.ApiResponse;

namespace WeChooz.TechAssessment.Web.Admin
{
    [ApiController]
    [Route("_api/admin/participants")]
    public class ParticipantsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ParticipantsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> GetParticipants()
        {
            var participants = await _context.Participants
                .Include(p => p.Sessions)
                .ThenInclude(s => s.Cours)
                .AsNoTracking()
                .Select(p => new ParticipantRequestDto
                {
                    ParticipantId = p.Id,
                    Nom = p.Nom.ToUpper(),
                    Prenom = p.Prenom.ToLower(),
                    Entreprise = p.Entreprise,
                    Email = p.Email,
                    Sessions = p.Sessions.Select(s => new SessionParticipantDto
                    {
                        Date = s.Date,
                        CoursName = s.Cours.Nom,
                        Cible = s.Cours.Cible
                    }).ToList()
                })
                .AsNoTracking()
                .ToListAsync();


            return Ok(new ApiResponse<List<ParticipantRequestDto>>(participants ?? []));
        }

        [HttpGet]
        [Route("{participantId}")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> GetParticipantById(int participantId)
        {
            var participant = await _context.Participants
                .Include(p => p.Sessions)
                .ThenInclude(s => s.Cours)
                .AsNoTracking()
                .Select(p => new ParticipantRequestDto
                {
                    ParticipantId = p.Id,
                    Nom = p.Nom.ToUpper(),
                    Prenom = p.Prenom.ToLower(),
                    Entreprise = p.Entreprise,
                    Email = p.Email,
                    Sessions = p.Sessions.Select(s => new SessionParticipantDto
                    {
                        Date = s.Date,
                        CoursName = s.Cours.Nom,
                        Cible = s.Cours.Cible
                    }).ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.ParticipantId == participantId);

            if (participant is null)
            {
                return NotFound(new ApiResponse<ParticipantRequestDto>("Participant not found"));
            }

            return Ok(new ApiResponse<ParticipantRequestDto>(participant));
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "formation, sales")]
        public async Task<IActionResult> AddParticipant([FromBody] ParticipantCreateDto dto)
        {
            if (dto is null)
            {
                return BadRequest(new ApiResponse<Participant>("Argument null expception"));
            }

            var newParticipant = new Participant
            {
                Nom = dto.Nom,
                Prenom = dto.Prenom,
                Email = dto.Email,
                Entreprise = dto.Entreprise
            };

            _context.Participants.Add(newParticipant);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetParticipantById), new { participantId = newParticipant.Id }, newParticipant);
        }
    }
}
