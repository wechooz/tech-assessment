namespace Projects
{
    public sealed class WeChooz_TechAssessment_Database_SqlServer
    {
        public string ProjectPath { get; } = ResolveProjectPath();

        private static string ResolveProjectPath()
        {
            var relativePath = Path.Combine("..", "..", "..", "..", "WeChooz.TechAssessment.Database.SqlServer", "WeChooz.TechAssessment.Database.SqlServer.csproj");
            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, relativePath));
        }
    }
}
