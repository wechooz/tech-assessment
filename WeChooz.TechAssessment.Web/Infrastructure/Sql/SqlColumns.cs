namespace WeChooz.TechAssessment.Web.Infrastructure.Sql;

internal static class SqlColumns
{
    internal static class Course
    {
        public const string Table = "dbo.[Course]";
        public static string Basic(string alias = "c") => $"{alias}.Id, {alias}.Title, {alias}.Audience, {alias}.DeliveryMode";
        public static string Detail(string alias = "c") => $"{alias}.Id, {alias}.Title, {alias}.ShortDescription, {alias}.LongDescriptionMarkdown, {alias}.LongDescriptionHtml, {alias}.Audience, {alias}.DeliveryMode, {alias}.DurationDays, {alias}.MaxCapacity, {alias}.DefaultTrainerId";
    }

    internal static class Trainer
    {
        public const string Table = "dbo.[Trainer]";
        public static string Basic(string alias = "t") => $"{alias}.Id, {alias}.FirstName, {alias}.LastName, {alias}.Email";
        public static string DisplayName(string alias = "t") => $"CASE WHEN {alias}.Id IS NULL THEN NULL ELSE ({alias}.FirstName + ' ' + {alias}.LastName) END AS TrainerName";
        public static string DisplayNameRaw(string alias = "t") => $"CASE WHEN {alias}.Id IS NULL THEN NULL ELSE ({alias}.FirstName + ' ' + {alias}.LastName) END";
    }

    internal static class Session
    {
        public const string Table = "dbo.[Session]";

        public static string AdminList(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
{sessionAlias}.Id,
{sessionAlias}.CourseId,
{courseAlias}.Title AS CourseTitle,
{sessionAlias}.TrainerId,
{Trainer.DisplayNameRaw(trainerAlias)} AS TrainerName,
{sessionAlias}.StartDate,
{sessionAlias}.DurationHours,
{sessionAlias}.DeliveryMode,
{sessionAlias}.SeatsTotal,
{sessionAlias}.SeatsTaken
""";

        public static string PublicList(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
{sessionAlias}.Id,
{courseAlias}.Title,
{courseAlias}.ShortDescription,
{courseAlias}.Audience,
{sessionAlias}.StartDate,
{sessionAlias}.DurationHours,
{sessionAlias}.DeliveryMode,
({sessionAlias}.SeatsTotal - {sessionAlias}.SeatsTaken) AS SeatsLeft,
{Trainer.DisplayNameRaw(trainerAlias)} AS TrainerName
""";

        public static string PublicDetail(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
{sessionAlias}.Id,
{courseAlias}.Id AS CourseId,
{courseAlias}.Title,
{courseAlias}.ShortDescription,
{courseAlias}.LongDescriptionMarkdown,
{courseAlias}.LongDescriptionHtml,
{courseAlias}.Audience,
{sessionAlias}.StartDate,
{sessionAlias}.DurationHours,
{sessionAlias}.DeliveryMode,
{sessionAlias}.SeatsTotal,
{sessionAlias}.SeatsTaken,
({sessionAlias}.SeatsTotal - {sessionAlias}.SeatsTaken) AS SeatsLeft,
{sessionAlias}.TrainerId,
{trainerAlias}.FirstName AS TrainerFirstName,
{trainerAlias}.LastName  AS TrainerLastName,
{trainerAlias}.Email     AS TrainerEmail
""";

        public static string AdminDetail(string alias = "s") =>
$"""
{alias}.Id,
{alias}.CourseId,
{alias}.TrainerId,
{alias}.StartDate,
{alias}.DurationHours,
{alias}.DeliveryMode,
{alias}.SeatsTotal,
{alias}.SeatsTaken
""";
    }

    internal static class Participant
    {
        public const string Table = "dbo.[Participant]";
        public static string List(string alias = "p") =>
$"""
{alias}.Id,
{alias}.FirstName,
{alias}.LastName,
{alias}.Email,
{alias}.CompanyName,
{alias}.AdminNote,
{alias}.CreatedAt,
{alias}.UpdatedAt
""";
    }

    internal static class Enrollment
    {
        public const string Table = "dbo.[Enrollment]";
    }
}
