namespace WeChooz.TechAssessment.Web.Infrastructure.Constants;

internal static class Sorting
{
    internal static class Directions
    {
        public const string Ascending = "asc";
        public const string Descending = "desc";
        public const string Default = Ascending;

        public static readonly string[] Allowed = [Ascending, Descending];
    }

    internal static class Public
    {
        public const string StartDate = "startdate";
        public const string Title = "title";

        public const string DefaultColumn = StartDate;
        public const string DefaultDirection = Directions.Ascending;

        public static readonly string[] AllowedColumns = [StartDate, Title];
    }

    internal static class Admin
    {
        public const string CoursesTitle = "title";
        public const string SessionsStartDate = "startdate";
        public const string ParticipantsLastName = "lastname";
        public const string ParticipantsFirstName = "firstname";

        public static readonly string[] AllowedColumns =
        [
            CoursesTitle,
            SessionsStartDate,
            ParticipantsLastName,
            ParticipantsFirstName
        ];
    }
}
