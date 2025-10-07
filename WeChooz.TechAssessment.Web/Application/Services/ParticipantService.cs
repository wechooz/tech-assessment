using WeChooz.TechAssessment.Web.Domain.Entities;
using WeChooz.TechAssessment.Web.Domain.Interfaces;

namespace WeChooz.TechAssessment.Web.Application.Services;

public class ParticipantService : IParticipantService
{
    private readonly IParticipantRepository _participantRepository;
    private readonly ISessionRepository _sessionRepository;

    public ParticipantService(IParticipantRepository participantRepository, ISessionRepository sessionRepository)
    {
        _participantRepository = participantRepository;
        _sessionRepository = sessionRepository;
    }

    public async Task<IEnumerable<Participant>> GetAllParticipantsAsync()
    {
        return await _participantRepository.GetAllAsync();
    }

    public async Task<Participant?> GetParticipantByIdAsync(int id)
    {
        return await _participantRepository.GetByIdAsync(id);
    }

    public async Task<Participant> CreateParticipantAsync(Participant participant)
    {
        if (participant == null)
            throw new ArgumentNullException(nameof(participant));

        ValidateParticipant(participant);

        if (!await IsEmailAvailableAsync(participant.Email))
            throw new InvalidOperationException($"Email '{participant.Email}' is already in use");

        var participantId = await _participantRepository.AddAsync(participant);
        return await _participantRepository.GetByIdAsync(participantId)
               ?? throw new InvalidOperationException("Failed to create participant");
    }

    public async Task<bool> UpdateParticipantAsync(Participant participant)
    {
        if (participant == null)
            throw new ArgumentNullException(nameof(participant));

        ValidateParticipant(participant);

        var existingParticipant = await _participantRepository.GetByIdAsync(participant.Id);
        if (existingParticipant == null)
            return false;

        if (!await IsEmailAvailableAsync(participant.Email, participant.Id))
            throw new InvalidOperationException($"Email '{participant.Email}' is already in use by another participant");

        return await _participantRepository.UpdateAsync(participant);
    }

    public async Task<bool> DeleteParticipantAsync(int id)
    {
        return await _participantRepository.DeleteAsync(id);
    }

    public async Task<bool> IsEmailAvailableAsync(string email, int? excludeParticipantId = null)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;
        if (excludeParticipantId.HasValue)
        {
            var existingParticipant = await _participantRepository.GetByEmailAsync(email);
            return existingParticipant == null || existingParticipant.Id == excludeParticipantId.Value;
        }

        var emailExists = await _participantRepository.EmailExistsAsync(email);
        return !emailExists;
    }

    public async Task<IEnumerable<Participant>> SearchParticipantsAsync(string searchTerm)
    {
        var allParticipants = await GetAllParticipantsAsync();

        if (string.IsNullOrWhiteSpace(searchTerm))
            return allParticipants;

        return allParticipants.Where(p =>
            p.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            p.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            p.Email.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            p.CompanyName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Participant>> GetParticipantsByCompanyAsync(string companyName)
    {
        var allParticipants = await GetAllParticipantsAsync();

        if (string.IsNullOrWhiteSpace(companyName))
            return Enumerable.Empty<Participant>();

        return allParticipants.Where(p =>
            p.CompanyName.Equals(companyName, StringComparison.OrdinalIgnoreCase));
    }

    public async Task<IEnumerable<Session>> GetParticipantSessionsAsync(int participantId)
    {
        var participant = await _participantRepository.GetWithSessionsAsync(participantId);
        if (participant == null)
            throw new ArgumentException("Participant not found", nameof(participantId));
        if (participant.Sessions == null)
            throw new ArgumentException("Participant has no sessions found", nameof(participantId));
        return participant.Sessions;
    }

    private static void ValidateParticipant(Participant participant)
    {
        if (string.IsNullOrWhiteSpace(participant.FirstName))
            throw new ArgumentException("First name is required", nameof(participant));

        if (string.IsNullOrWhiteSpace(participant.LastName))
            throw new ArgumentException("Last name is required", nameof(participant));

        if (string.IsNullOrWhiteSpace(participant.Email))
            throw new ArgumentException("Email is required", nameof(participant));

        if (!IsValidEmail(participant.Email))
            throw new ArgumentException("Invalid email format", nameof(participant));

        if (string.IsNullOrWhiteSpace(participant.CompanyName))
            throw new ArgumentException("Company name is required", nameof(participant));
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
}
