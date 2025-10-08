namespace WeChooz.TechAssessment.Web.ApiModels;


public class GetTrainerByIdRequest
{
    public int Id { get; set; }
}

public class CreateTrainerRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class UpdateTrainerRequest
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
}

public class DeleteTrainerRequest
{
    public int Id { get; set; }
}

public class SearchTrainersRequest
{
    public string? Q { get; set; }
}

public class GetTrainerCoursesRequest
{
    public int Id { get; set; }
}

public class CheckTrainerAvailabilityRequest
{
    public int Id { get; set; }
    public DateTime StartDate { get; set; }
}

public class TrainerAvailabilityResponse
{
    public int TrainerId { get; set; }
    public DateTime StartDate { get; set; }
    public bool IsAvailable { get; set; }
}
