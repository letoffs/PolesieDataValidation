
using Microsoft.Data.SqlClient;
using PolesieDataValidation.Data;

namespace PolesieDataValidation.Services;

public class AuthenticationService
{
    public static void EnsureInitialAdmin()
    {
        using var connection = Database.GetConnection();
        connection.Open();

        const string checkSql = @"
            SELECT COUNT(*)
            FROM dbo.Users
            WHERE Login = @Login;";

        using var checkCommand = new SqlCommand(checkSql, connection);
        checkCommand.Parameters.AddWithValue("@Login", "admin");

        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

        if (count > 0)
            return;

        string passwordHash = PasswordHasher.HashPassword("admin123");

        const string insertSql = @"
            INSERT INTO dbo.Users
            (
                Login,
                PasswordHash,
                UserRole,
                FailedAttempts,
                IsLocked,
                IsActive,
                Role
            )
            VALUES
            (
                @Login,
                @PasswordHash,
                @UserRole,
                0,
                0,
                1,
                @Role
            );";

        using var insertCommand = new SqlCommand(insertSql, connection);

        insertCommand.Parameters.AddWithValue("@Login", "admin");
        insertCommand.Parameters.AddWithValue("@PasswordHash", passwordHash);
        insertCommand.Parameters.AddWithValue("@UserRole", "Администратор");
        insertCommand.Parameters.AddWithValue("@Role", "Администратор");

        insertCommand.ExecuteNonQuery();
    }

    public static bool Authenticate(
        string login,
        string password,
        out string roleName,
        out string errorMessage)
    {
        roleName = string.Empty;
        errorMessage = string.Empty;

        using var connection = Database.GetConnection();
        connection.Open();

        const string sql = @"
            SELECT
                PasswordHash,
                UserRole,
                IsActive,
                IsLocked
            FROM dbo.Users
            WHERE Login = @Login;";

        using var command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@Login", login);

        using var reader = command.ExecuteReader();

        if (!reader.Read())
        {
            errorMessage = "Пользователь с таким логином не найден.";
            return false;
        }

        string passwordHash = reader["PasswordHash"].ToString() ?? "";
        string userRole = reader["UserRole"].ToString() ?? "";
        bool isActive = Convert.ToBoolean(reader["IsActive"]);
        bool isLocked = Convert.ToBoolean(reader["IsLocked"]);

        if (!isActive)
        {
            errorMessage = "Учётная запись неактивна.";
            return false;
        }

        if (isLocked)
        {
            errorMessage = "Учётная запись заблокирована.";
            return false;
        }

        if (!PasswordHasher.VerifyPassword(password, passwordHash))
        {
            errorMessage = "Неверный пароль.";
            return false;
        }

        roleName = userRole;
        return true;
    }
}
