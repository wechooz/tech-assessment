using System;

namespace WeChooz.TechAssessment.Web.Infrastructure.Repositories.Models;

internal sealed record SessionWriteModel(
    int CourseId,
    int? TrainerId,
    DateTime StartDate,
    int DurationHours,
    string DeliveryMode,
    int SeatsTotal,
    int SeatsTaken);
