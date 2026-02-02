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
    [Route("_api/admin/formateurs")]
    public class FormateursController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FormateursController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> GetFormateurs()
        {
            var result = await _context.Formateurs
                .Select(f => new FormateurDto
                {
                    Nom = f.Nom.ToUpper(),
                    Prenom = f.Prenom.ToLower()
                })
                .AsNoTracking()
                .ToListAsync(); //Pour un model plus complexe, il est recommandé d'utiliser et de retourner des Dtos

            return Ok(new ApiResponse<List<FormateurDto>>(result ?? []));
        }

        [HttpGet]
        [Route("{formateurId}")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> GetFormateurById(int formateurId)
        {
            var result = await _context.Formateurs
                .Include(f => f.Cours)
                .Select(f => new FormateurRequestDto
                {
                    Id = f.Id,
                    Nom = f.Nom.ToUpper(),
                    Prenom = f.Prenom.ToLower(),
                    Cours = f.Cours.Select(c => c.Nom).ToList()
                })
                .AsNoTracking()
                .FirstOrDefaultAsync(f => f.Id == formateurId);

            if (result is null)
            {
                return NotFound(new ApiResponse<FormateurRequestDto>("Formateur not found"));
            }

            return Ok(new ApiResponse<FormateurRequestDto>(result));
        }

        [HttpPost]
        [Route("")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> AddFormateur([FromBody] FormateurDto dto)
        {
            if (dto is null)
            {
                return BadRequest(new ApiResponse<Formateur>("Argument null expception"));
            }

            var newFormateur = new Formateur
            {
                Nom = dto.Nom,
                Prenom = dto.Prenom,
            };

            _context.Formateurs.Add(newFormateur);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFormateurById), new { formateurId = newFormateur.Id }, newFormateur);
        }
    }
}
