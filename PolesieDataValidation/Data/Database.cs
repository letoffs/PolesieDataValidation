using Microsoft.Data.SqlClient;

namespace PolesieDataValidation.Data;

public static class Database
{
    private const string ConnectionString =
        @"Server=MISHA-FRACTAL;Database=PolesieProduction;Trusted_Connection=True;TrustServerCertificate=True;";

    public static SqlConnection GetConnection()
    {
        return new SqlConnection(ConnectionString);
    }
}