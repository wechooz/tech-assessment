namespace WeChooz.TechAssessment.Web.Authentication;

public static class AdminPolicies
{
    public const string FormationOnly = "formation-only";
    public const string SalesOrFormation = "sales-or-formation";

    public static void AddAdminPolicies(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(FormationOnly, p => p.RequireRole("formation"));
            options.AddPolicy(SalesOrFormation, p => p.RequireRole("formation", "sales"));
        });
    }
}