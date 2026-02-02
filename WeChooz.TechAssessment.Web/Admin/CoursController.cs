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
    [Route("_api/admin/cours")]
    public class CoursController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> GetCours()
        {
            var result = await _context.Courses
                .Join(_context.Formateurs,
                    c => c.FormateurId,
                    f => f.Id,
                    (c, f) => new CoursRequestDto
                    {
                        Id = c.Id,
                        Nom = c.Nom,
                        Chapo = c.Chapo,
                        Capacite = c.Capacite,
                        Cible = c.Cible,
                        Duree = c.Duree,
                        FormateurFullName = $"{f.Nom.ToUpper()} {f.Prenom.ToLower()}"
                    }
                )
                .AsNoTracking()
                .ToListAsync();

            return Ok(new ApiResponse<List<CoursRequestDto>>(result ?? []));
        }

        [HttpGet]
        [Route("{coursId}")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> GetCoursById(int coursId)
        {
            var result = await _context.Courses
                .Join(_context.Formateurs,
                    c => c.FormateurId,
                    f => f.Id,
                    (c, f) => new CoursRequestDto
                    {
                        Id = c.Id,
                        Nom = c.Nom,
                        Chapo = c.Chapo,
                        Capacite = c.Capacite,
                        Cible = c.Cible,
                        Duree = c.Duree,
                        FormateurFullName = $"{f.Nom.ToUpper()} {f.Prenom.ToLower()}"
                    }
                )
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == coursId);

            if(result is null)
            {
                return NotFound(new ApiResponse<CoursRequestDto>("Cours not found"));
            };
            
            return Ok(new ApiResponse<CoursRequestDto>(result));
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> AddCours([FromBody] CoursCreateDto dto)
        {
            if(dto is null)
            {
                return BadRequest(new ApiResponse<Cours>("Argument null expception"));
            }

            var newCours = new Cours
            {
                Nom = dto.Nom,
                Chapo = dto.Chapo,
                Capacite = dto.Capacite,
                Cible = dto.Cible,
                Description = dto.Description,
                Duree = dto.Duree,
                FormateurId = dto.FormateurId
            };

            _context.Courses.Add(newCours);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCoursById), new { coursId = newCours.Id }, newCours);
        }

        [HttpPatch]
        [Route("{coursId}/formateur/add")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> AddFormateurToCours([FromRoute] int coursId, [FromBody] int formateurId)
        {

            var cours = _context.Courses.FirstOrDefault(s => s.Id == coursId);

            if (cours is null)
            {
                return NotFound(new ApiResponse<Cours>("Cours not found"));
            }

            var formateur = _context.Formateurs.FirstOrDefault(p => p.Id == formateurId);
            if (formateur is null)
            {
                return NotFound(new ApiResponse<Formateur>("Formateur not found"));
            }

            cours.FormateurId = formateurId;
            await _context.SaveChangesAsync();

            var dto = new CoursRequestDto
            {
                Id = cours.Id,
                Nom = cours.Nom,
                Chapo = cours.Chapo,
                Capacite = cours.Capacite,
                Cible = cours.Cible,
                Duree = cours.Duree,
                FormateurFullName = $"{formateur.Nom.ToUpper()} {formateur.Prenom.ToLower()}"
            };

            return Ok(dto);
        }
    }
}
