
using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using PawFect_Match.Data;

namespace PawFect_Match.Services
{
    public static class SeedDataRunner
    {
        private const string AdminPassword = "Admin@123";
        private const string AdopterPassword = "Adopter@123";

        public static void Run()
        {
            string scriptPath = Path.Combine(
                AppContext.BaseDirectory,
                "Database",
                "PawfectMatch_SeedData.sql");

            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException(
                    "Seed SQL file not found.",
                    scriptPath);
            }

            AuthenticationService authentication =
                new AuthenticationService();

            string adminHash =
                authentication.HashPassword(AdminPassword);

            string adopterHash =
                authentication.HashPassword(AdopterPassword);

            string script = File.ReadAllText(scriptPath);

            // Replace the complete admin hash declaration.
            script = Regex.Replace(
                script,
                @"DECLARE\s+@AdminPasswordHash\s+NVARCHAR\s*\(\s*500\s*\)\s*=\s*N'[^']*'\s*;",
                _ => "DECLARE @AdminPasswordHash NVARCHAR(500) = N'" +
                     adminHash + "';",
                RegexOptions.IgnoreCase);

            // Replace the complete adopter hash declaration.
            script = Regex.Replace(
                script,
                @"DECLARE\s+@AdopterPasswordHash\s+NVARCHAR\s*\(\s*500\s*\)\s*=\s*N'[^']*'\s*;",
                _ => "DECLARE @AdopterPasswordHash NVARCHAR(500) = N'" +
                     adopterHash + "';",
                RegexOptions.IgnoreCase);

            // Verify that both generated hashes have the expected format.
            if (!adminHash.StartsWith("PBKDF2$SHA256$100000$") ||
                !adopterHash.StartsWith("PBKDF2$SHA256$100000$"))
            {
                throw new InvalidOperationException(
                    "Generated password hashes have an invalid format.");
            }

            // Verify that both SQL declarations were replaced.
            if (script.Contains("PASTE_YOUR_ADMIN_HASH_HERE") ||
                script.Contains("PASTE_YOUR_ADOPTER_HASH_HERE"))
            {
                throw new InvalidOperationException(
                    "Password hash placeholders remain in the SQL script.");
            }

            string[] batches = Regex.Split(
                script,
                @"^[ \t]*GO[ \t]*\r?$",
                RegexOptions.Multiline |
                RegexOptions.IgnoreCase);

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                foreach (string batch in batches)
                {
                    if (string.IsNullOrWhiteSpace(batch))
                        continue;

                    using (SqlCommand command =
                        new SqlCommand(batch, connection))
                    {
                        command.CommandTimeout = 120;
                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
