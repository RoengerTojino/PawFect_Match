using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using PawFect_Match.Data;

namespace PawFect_Match.Services
{
    public static class DatabaseInitializer
    {
        private const string DatabaseName = "DB_PawfectMatch";

        public static void Initialize()
        {
            // Ensure the shared project database exists on this SQL Server.
            using (SqlConnection connection = DatabaseConnection.GetMasterConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(
                    "IF DB_ID(@DatabaseName) IS NULL " +
                    "BEGIN " +
                    "DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + QUOTENAME(@DatabaseName); " +
                    "EXEC(@sql); " +
                    "END;", connection))
                {
                    command.Parameters.AddWithValue("@DatabaseName", DatabaseName);
                    command.CommandTimeout = 120;
                    command.ExecuteNonQuery();
                }
            }

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                // A complete existing schema is left untouched.
                using (SqlCommand command = new SqlCommand(
                    "SELECT CASE WHEN OBJECT_ID('dbo.tbl_Users', 'U') IS NOT NULL " +
                    "AND OBJECT_ID('dbo.tbl_Animals', 'U') IS NOT NULL " +
                    "AND OBJECT_ID('dbo.tbl_Applications', 'U') IS NOT NULL " +
                    "THEN 1 ELSE 0 END;", connection))
                {
                    if (Convert.ToInt32(command.ExecuteScalar()) == 1)
                        return;
                }

                string schemaPath = Path.Combine(
                    AppContext.BaseDirectory,
                    "Database",
                    "PawfectMatch_Schema.sql");

                if (!File.Exists(schemaPath))
                    throw new FileNotFoundException("Database schema file not found.", schemaPath);

                string script = File.ReadAllText(schemaPath);

                // The application is already connected to the target database.
                script = Regex.Replace(
                    script,
                    @"^\s*CREATE\s+DATABASE\s+DB_PawfectMatch\s*;\s*$",
                    "",
                    RegexOptions.Multiline | RegexOptions.IgnoreCase);

                script = Regex.Replace(
                    script,
                    @"^\s*USE\s+DB_PawfectMatch\s*;\s*$",
                    "",
                    RegexOptions.Multiline | RegexOptions.IgnoreCase);

                string[] batches = Regex.Split(
                    script,
                    @"^[ \t]*GO[ \t]*\r?$",
                    RegexOptions.Multiline | RegexOptions.IgnoreCase);

                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch))
                        continue;

                    using (SqlCommand command = new SqlCommand(batch, connection))
                    {
                        command.CommandTimeout = 120;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}