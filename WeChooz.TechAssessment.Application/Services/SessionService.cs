using AutoMapper;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Enums;
using WeChooz.TechAssessment.Domain.Exceptions;
using WeChooz.TechAssessment.Infrastructure.Repositories.Command;
using WeChooz.TechAssessment.Infrastructure.Repositories.Query;

namespace WeChooz.TechAssessment.Application.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionCommandRepository _sessionCommandRepository;
        private readonly ISessionQueryRepository _sessionQueryRepository;
        private readonly IMapper _mapper;

        public SessionService(ISessionCommandRepository sessionCommandRepository, 
            ISessionQueryRepository sessionQueryRepository, IMapper mapper)
        {
            _sessionCommandRepository = sessionCommandRepository;
            _sessionQueryRepository = sessionQueryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<SessionDto>> GetAllAsync(
            TargetAudience? population = null,
            DeliveryMode? mode = null,
            DateTime? startDateMin = null,
            DateTime? startDateMax = null)
        {
            try
            {
                var sessions = await _sessionQueryRepository.GetAllAsync(
                    s =>
                        (population == null || s.Course.TargetPopulation == population) &&
                        (mode == null || s.Mode == mode) &&
                        (startDateMin == null || s.StartDate >= startDateMin) &&
                        (startDateMax == null || s.StartDate <= startDateMax),
                    s => s.Course,
                    s => s.Participants
                );

                return _mapper.Map<IEnumerable<SessionDto>>(sessions);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SessionDto?> GetByIdAsync(int id)
        {
            try
            {
                var session = await _sessionQueryRepository.GetByIdAsync(id, s => s.Course, s => s.Participants);
                if (session != null)
                {
                    return _mapper.Map<SessionDto?>(session);
                }
                else
                {
                    throw new NotFoundException($"Could not find a session with id {id}");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<SessionDto> CreateAsync(SessionDto dto)
        {
            try
            {
                var existing = await _sessionQueryRepository.GetByIdAsync(dto.Id);
                {
                    if (existing != null)
                    {
                        throw new DuplicateItemException($"A session with the same Id already exists.");
                    }
                }
                var entity = _mapper.Map<Session>(dto);
                await _sessionCommandRepository.AddAsync(entity);
                return _mapper.Map<SessionDto>(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(SessionDto dto)
        {
            try
            {
                var entity = await _sessionQueryRepository.GetByIdAsync(dto.Id, s => s.Participants);
                if (entity == null)
                {
                    throw new NotFoundException($"Could not find a session with id {dto.Id}");
                }
                _mapper.Map(dto, entity);
                await _sessionCommandRepository.Update(entity);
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
                var entity = await _sessionQueryRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    throw new NotFoundException($"Could not find a session with id {id}");
                }
                await _sessionCommandRepository.Remove(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
