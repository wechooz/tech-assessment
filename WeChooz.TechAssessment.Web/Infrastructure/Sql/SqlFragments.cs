using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using WeChooz.TechAssessment.Web.Infrastructure.Constants;

namespace WeChooz.TechAssessment.Web.Infrastructure.Sql;

internal static class SqlFragments
{
    public static string CourseDetail(string alias = "c") =>
$"""
SELECT
    {SqlColumns.Course.Detail(alias)}
FROM {SqlColumns.Course.Table} {alias}
WHERE {alias}.Id = @Id;
""";

    public static string TrainerDetail(string alias = "t") =>
$"""
SELECT
    {SqlColumns.Trainer.Basic(alias)}
FROM {SqlColumns.Trainer.Table} {alias}
WHERE {alias}.Id = @Id;
""";

    public static string SessionDetail(string alias = "s") =>
$"""
SELECT
    {SqlColumns.Session.AdminDetail(alias)}
FROM {SqlColumns.Session.Table} {alias}
WHERE {alias}.Id = @Id;
""";

    public static string SessionAdminList(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
SELECT
    {SqlColumns.Session.AdminList(sessionAlias, courseAlias, trainerAlias)}
{SessionFromCourseAndTrainer(sessionAlias, courseAlias, trainerAlias)}
""";

    public static string ParticipantList(string alias = "p") =>
$"""
SELECT
    {SqlColumns.Participant.List(alias)},
    ISNULL(stats.EnrollmentCount, 0) AS EnrollmentCount,
    lastEnroll.LastSessionStartDate,
    lastEnroll.LastSessionTitle
FROM {SqlColumns.Participant.Table} AS {alias}
OUTER APPLY (
    SELECT COUNT(*) AS EnrollmentCount
    FROM {SqlColumns.Enrollment.Table} AS e
    WHERE e.ParticipantId = {alias}.Id
) AS stats
OUTER APPLY (
    SELECT TOP(1)
        s.StartDate AS LastSessionStartDate,
        c.Title AS LastSessionTitle
    FROM {SqlColumns.Enrollment.Table} AS e
    JOIN {SqlColumns.Session.Table} AS s ON s.Id = e.SessionId
    JOIN {SqlColumns.Course.Table} AS c ON c.Id = s.CourseId
    WHERE e.ParticipantId = {alias}.Id
    ORDER BY s.StartDate DESC
) AS lastEnroll
""";

    public static string ParticipantDetail(string alias = "p") =>
$"""
SELECT
    {SqlColumns.Participant.List(alias)},
    ISNULL(stats.EnrollmentCount, 0) AS EnrollmentCount,
    lastEnroll.LastSessionStartDate,
    lastEnroll.LastSessionTitle
FROM {SqlColumns.Participant.Table} AS {alias}
OUTER APPLY (
    SELECT COUNT(*) AS EnrollmentCount
    FROM {SqlColumns.Enrollment.Table} AS e
    WHERE e.ParticipantId = {alias}.Id
) AS stats
OUTER APPLY (
    SELECT TOP(1)
        s.StartDate AS LastSessionStartDate,
        c.Title AS LastSessionTitle
    FROM {SqlColumns.Enrollment.Table} AS e
    JOIN {SqlColumns.Session.Table} AS s ON s.Id = e.SessionId
    JOIN {SqlColumns.Course.Table} AS c ON c.Id = s.CourseId
    WHERE e.ParticipantId = {alias}.Id
    ORDER BY s.StartDate DESC
) AS lastEnroll
WHERE {alias}.Id = @Id;
""";

    public static string ParticipantEnrollmentHistory() =>
$"""
SELECT
    e.SessionId,
    c.Title AS CourseTitle,
    s.StartDate,
    s.DeliveryMode
FROM {SqlColumns.Enrollment.Table} AS e
JOIN {SqlColumns.Session.Table} AS s ON s.Id = e.SessionId
JOIN {SqlColumns.Course.Table} AS c ON c.Id = s.CourseId
WHERE e.ParticipantId = @Id
ORDER BY s.StartDate DESC;
""";

    public static string PublicSessionsBase(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
WITH S AS (
    SELECT
        {SqlColumns.Session.PublicList(sessionAlias, courseAlias, trainerAlias)},
        {sessionAlias}.SeatsTotal,
        {sessionAlias}.SeatsTaken
    {SessionFromCourseAndTrainer(sessionAlias, courseAlias, trainerAlias)}
    WHERE (@audience IS NULL OR {courseAlias}.Audience = @audience)
      AND (@mode     IS NULL OR {sessionAlias}.DeliveryMode = @mode)
      AND (@startFrom IS NULL OR {sessionAlias}.StartDate >= @startFrom)
      AND (@startTo   IS NULL OR {sessionAlias}.StartDate <= @startTo)
)
SELECT COUNT(*) OVER() AS Total,
       Id,
       Title,
       ShortDescription,
       Audience,
       StartDate,
       DurationHours,
       DeliveryMode,
       SeatsLeft,
       TrainerName
FROM S
""";

    public static string PublicSessionsList(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
SELECT
    {SqlColumns.Session.PublicList(sessionAlias, courseAlias, trainerAlias)}
{SessionFromCourseAndTrainer(sessionAlias, courseAlias, trainerAlias)}
WHERE (@audience IS NULL OR {courseAlias}.Audience = @audience)
  AND (@mode     IS NULL OR {sessionAlias}.DeliveryMode = @mode)
  AND (@startFrom IS NULL OR {sessionAlias}.StartDate >= @startFrom)
  AND (@startTo   IS NULL OR {sessionAlias}.StartDate <= @startTo)
""";

    public static string PublicSessionDetail(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t") =>
$"""
SELECT
    {SqlColumns.Session.PublicDetail(sessionAlias, courseAlias, trainerAlias)}
{SessionFromCourseAndTrainer(sessionAlias, courseAlias, trainerAlias)}
WHERE {sessionAlias}.Id = @id;
""";

    public static string SessionFromCourseAndTrainer(string sessionAlias = "s", string courseAlias = "c", string trainerAlias = "t")
        => $"""
FROM {SqlColumns.Session.Table} {sessionAlias}
JOIN {SqlColumns.Course.Table} {courseAlias} ON {courseAlias}.Id = {sessionAlias}.CourseId
LEFT JOIN {SqlColumns.Trainer.Table} {trainerAlias} ON {trainerAlias}.Id = {sessionAlias}.TrainerId
""";

    public static string OrderBySafe(string requestedKey, IReadOnlyDictionary<string, string> columnMap, string direction, string defaultKey)
    {
        if (!columnMap.TryGetValue(requestedKey, out var column))
        {
            column = columnMap[defaultKey];
        }

        var dir = string.Equals(direction, Sorting.Directions.Descending, StringComparison.OrdinalIgnoreCase) ? "DESC" : "ASC";
        return $"ORDER BY {column} {dir}";
    }

    public static string OrderByDescending(string column) => $"ORDER BY {column} DESC";
    public static string OrderByAscending(string column) => $"ORDER BY {column} ASC";
}
