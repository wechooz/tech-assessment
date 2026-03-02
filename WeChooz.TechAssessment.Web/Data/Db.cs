using System.Data;
using Microsoft.Data.SqlClient;

namespace WeChooz.TechAssessment.Web.Data;

public static class Db
{
    public static IDbConnection Open(IConfiguration config)
    {
        var cs = config.GetConnectionString("formation")
                 ?? config.GetConnectionString("Formation")
                 ?? throw new InvalidOperationException("Missing connection string for 'formation'.");

        var cnn = new SqlConnection(cs);
        cnn.Open();
        return cnn;
    }
}