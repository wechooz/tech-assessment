using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Exceptions;

namespace WeChooz.TechAssessment.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ParticipantsController : ControllerBase
    {
        private readonly IParticipantService _participantService;

        public ParticipantsController(IParticipantService participantService)
        {
            _participantService = participantService;
        }

        /// <summary>
        /// Gets all participants subscribing to a session
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        [HttpGet("session/{sessionId:int}")]
        [Authorize(Roles = "formation,sales")]
        public async Task<ActionResult<IEnumerable<ParticipantDto>>> GetBySession(int sessionId)
        {
            var result = await _participantService.GetBySessionAsync(sessionId);
            if (result.Any())
                return Ok(result);
            else
                return NoContent();
        }

        /// <summary>
        /// Allows a public user to subscribe to a session
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ActionResult<ParticipantDto>> Add(ParticipantDto dto)
        {
            try
            {
                var created = await _participantService.AddAsync(dto);
                return CreatedAtAction(nameof(GetBySession), new { sessionId = dto.SessionId }, created);
            }
            catch (DuplicateItemException ex)
            {
                return Conflict(ex.Message);
            }
        }

        /// <summary>
        /// Deletes a participant's subscription to a session
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "formation,sales")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _participantService.DeleteAsync(id);
                return Ok();
            }
            catch (NotFoundException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
