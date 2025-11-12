using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Domain.Exceptions;

namespace WeChooz.TechAssessment.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SessionsController : ControllerBase
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SessionDto>>> GetAll(
            [FromQuery] TargetAudience? population,
            [FromQuery] DeliveryMode? mode,
            [FromQuery] DateTime? startDateMin,
            [FromQuery] DateTime? startDateMax)
        {
            var result = await _sessionService.GetAllAsync(population, mode, startDateMin, startDateMax);
            if (result.Any())
                return Ok(result);
            else
                return NoContent();
        }

        /// <summary>
        /// Retrieves the <see cref="SessionDto"/> with the provided id
        /// </summary>
        /// <param name="id"></param>
        [HttpGet("{id:int}")]
        public async Task<ActionResult<SessionDto>> GetById(int id)
        {
            try
            {
                var session = await _sessionService.GetByIdAsync(id);
                return Ok(session);
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Creates a new <see cref="SessionDto"/>
        /// </summary>
        /// <param name="dto"></param>
        [HttpPost]
        [Authorize(Roles = "formation")]
        public async Task<ActionResult<SessionDto>> Create(SessionDto dto)
        {
            try
            {
                var created = await _sessionService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (DuplicateItemException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Updates an existing <see cref="SessionDto"/> having the provided id
        /// </summary>
        /// <param name="id"></param>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut("{id:int}")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> Update(int id, SessionDto dto)
        {
            try
            {
                if (id != dto.Id) return BadRequest();
                await _sessionService.UpdateAsync(dto);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }

        /// <summary>
        /// Deletes an existing <see cref="SessionDto"/> having the provided id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "formation")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _sessionService.DeleteAsync(id);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
