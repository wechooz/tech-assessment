using AutoMapper;
using WeChooz.TechAssessment.Application.Contracts;
using WeChooz.TechAssessment.Application.DTOs;
using WeChooz.TechAssessment.Domain.Entities;
using WeChooz.TechAssessment.Domain.Exceptions;
using WeChooz.TechAssessment.Infrastructure.Repositories.Command;
using WeChooz.TechAssessment.Infrastructure.Repositories.Query;

namespace WeChooz.TechAssessment.Application.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseCommandRepository _courseCommandRepository;
        private readonly ICourseQueryRepository _courseQueryRepository;
        private readonly IMapper _mapper;

        public CourseService(ICourseCommandRepository courseCommandRepository,
            ICourseQueryRepository courseQueryRepository, IMapper mapper)
        {
            _courseCommandRepository = courseCommandRepository;
            _courseQueryRepository = courseQueryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            try
            {
                var courses = await _courseQueryRepository.GetAllAsync();
                return _mapper.Map<IEnumerable<CourseDto>>(courses);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            try
            {
                var course = await _courseQueryRepository.GetByIdAsync(id);
                if (course != null)
                {
                    return _mapper.Map<CourseDto?>(course);
                }
                else
                {
                    throw new NotFoundException($"Could not find a course with id {id}");
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<CourseDto> CreateAsync(CourseDto dto)
        {
            try
            {
                var existing = await _courseQueryRepository.GetByIdAsync(dto.Id);
                {
                    if (existing != null)
                    {
                        throw new DuplicateItemException($"A course with the same Id already exists.");
                    }
                }
                var entity = _mapper.Map<Course>(dto);
                await _courseCommandRepository.AddAsync(entity);
                return _mapper.Map<CourseDto>(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task UpdateAsync(CourseDto dto)
        {
            try
            {
                var entity = await _courseQueryRepository.GetByIdAsync(dto.Id);
                if (entity == null)
                {
                    throw new NotFoundException($"Could not find a course with id {dto.Id}");
                }
                _mapper.Map(dto, entity);
                await _courseCommandRepository.Update(entity);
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
                var entity = await _courseQueryRepository.GetByIdAsync(id);
                if (entity == null)
                {
                    throw new NotFoundException($"Could not find a course with id {id}");
                }
                await _courseCommandRepository.Remove(entity);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}