
using System;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;
using PawFect_Match.Data;

namespace PawFect_Match.Services
{
    public static class SeedDataRunner
    {
        // Development-only demo credentials.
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

            const string adminPattern =
                @"DECLARE\s+@AdminPasswordHash\s+NVARCHAR\s*\(\s*500\s*\)\s*=\s*N'[^']*'\s*;";

            const string adopterPattern =
                @"DECLARE\s+@AdopterPasswordHash\s+NVARCHAR\s*\(\s*500\s*\)\s*=\s*N'[^']*'\s*;";

            // Ensure each password declaration exists exactly once.
            if (Regex.Matches(
                    script, adminPattern,
                    RegexOptions.IgnoreCase).Count != 1 ||
                Regex.Matches(
                    script, adopterPattern,
                    RegexOptions.IgnoreCase).Count != 1)
            {
                throw new InvalidOperationException(
                    "The SQL seed file must contain exactly one " +
                    "admin and one adopter password declaration.");
            }

            // Replace both declarations with generated hashes.
            script = Regex.Replace(
                script,
                adminPattern,
                _ => "DECLARE @AdminPasswordHash NVARCHAR(500) = N'" +
                     adminHash + "';",
                RegexOptions.IgnoreCase);

            script = Regex.Replace(
                script,
                adopterPattern,
                _ => "DECLARE @AdopterPasswordHash NVARCHAR(500) = N'" +
                     adopterHash + "';",
                RegexOptions.IgnoreCase);

            // Validate generated hash formats.
            if (!adminHash.StartsWith(
                    "PBKDF2$SHA256$100000$",
                    StringComparison.Ordinal) ||
                !adopterHash.StartsWith(
                    "PBKDF2$SHA256$100000$",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "Generated password hashes have an invalid format.");
            }

            // Ensure no original placeholders remain.
            if (script.Contains("PASTE_YOUR_GENERATED_ADMIN_HASH_HERE") ||
                script.Contains("PASTE_YOUR_GENERATED_ADOPTER_HASH_HERE") ||
                script.Contains("PASTE_YOUR_ADMIN_HASH_HERE") ||
                script.Contains("PASTE_YOUR_ADOPTER_HASH_HERE"))
            {
                throw new InvalidOperationException(
                    "Password hash placeholders remain in the SQL script.");
            }

            // Split SQL batches using the GO separator.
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
