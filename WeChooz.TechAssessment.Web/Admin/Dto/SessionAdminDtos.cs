namespace WeChooz.TechAssessment.Web.Admin.Dto
{
    public sealed record SessionAdminListItem(int Id, int CourseId, string CourseTitle, int? TrainerId, string? TrainerName, DateTime StartDate, int DurationHours, string DeliveryMode, int SeatsTotal, int SeatsTaken);
    public sealed record SessionAdminDetail(int Id, int CourseId, int? TrainerId, DateTime StartDate, int DurationHours, string DeliveryMode, int SeatsTotal, int SeatsTaken);
    public sealed record SessionCreateDto(int CourseId, int? TrainerId, DateTime StartDate, int? DurationHours, string DeliveryMode, int? SeatsTotal);
    public sealed record SessionUpdateDto(int CourseId, int? TrainerId, DateTime StartDate, int DurationHours, string DeliveryMode, int SeatsTotal, int SeatsTaken);
}
