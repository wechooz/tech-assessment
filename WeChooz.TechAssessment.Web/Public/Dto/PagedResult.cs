namespace WeChooz.TechAssessment.Web.Public.Dto
{
    public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
}
