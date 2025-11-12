using AutoMapper;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Exceptions;
using WeChooz.TechAssessment.Infrastructure.Repositories.Command;
using WeChooz.TechAssessment.Infrastructure.Repositories.Query;

namespace WeChooz.TechAssessment.Application.Services
{
    public class ParticipantService : IParticipantService
    {
        private readonly IParticipantCommandRepository _participantCommandRepository;
        private readonly IParticipantQueryRepository _participantQueryRepository;
        private readonly IMapper _mapper;

        public ParticipantService(IParticipantCommandRepository participantCommandRepository,
            IParticipantQueryRepository participantQueryRepository, IMapper mapper)
        {
            _participantCommandRepository = participantCommandRepository;
            _participantQueryRepository = participantQueryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ParticipantDto>> GetBySessionAsync(int sessionId)
        {
            try
            {
                var participants = await _participantQueryRepository.GetAllAsync(p => p.SessionId == sessionId);
                return _mapper.Map<IEnumerable<ParticipantDto>>(participants);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<ParticipantDto> AddAsync(ParticipantDto dto)
        {
            try
            {
                var existing = await _participantQueryRepository.GetAllAsync(
                    p => p.FirstName == dto.FirstName && p.LastName == dto.LastName
                    && p.Email == dto.Email && p.SessionId == dto.SessionId);
                if (existing.Any())
                {
                    throw new DuplicateItemException($"The participant is already subscribed to this session");
                }
                var entity = _mapper.Map<Participant>(dto);
                await _participantCommandRepository.AddAsync(entity);
                return _mapper.Map<ParticipantDto>(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                var entity = await _participantQueryRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    throw new NotFoundException($"Could not find a participant with id {id}");
                }
                await _participantCommandRepository.Remove(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
