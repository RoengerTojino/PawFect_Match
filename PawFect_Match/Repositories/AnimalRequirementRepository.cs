
using System;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AnimalRequirementRepository
    {
        // Add requirements for an animal.
        public void AddRequirements(AnimalRequirement requirement)
        {
            ValidateRequirement(requirement);

            // Never allow newly inserted requirements to be
            // automatically marked as verified.
            requirement.RequirementsVerified = false;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO tbl_AnimalRequirements
                    (
                        AnimalID,
                        RequiresFencedYard,
                        GoodWithChildren,
                        GoodWithOtherPets,
                        MinimumExperience,
                        RequirementNotes,
                        RequirementsVerified
                    )
                    VALUES
                    (
                        @AnimalID,
                        @RequiresFencedYard,
                        @GoodWithChildren,
                        @GoodWithOtherPets,
                        @MinimumExperience,
                        @RequirementNotes,
                        @RequirementsVerified
                    );";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddRequirementParameters(command, requirement);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
            }
        }

        // Retrieve requirements for a specific animal.
        public AnimalRequirement GetRequirementsByAnimalID(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT AnimalID,
                           RequiresFencedYard,
                           GoodWithChildren,
                           GoodWithOtherPets,
                           MinimumExperience,
                           RequirementNotes,
                           RequirementsVerified
                    FROM tbl_AnimalRequirements
                    WHERE AnimalID = @AnimalID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return ReadRequirement(reader);
                    }
                }
            }
        }

        // Update existing animal requirements.
        public bool UpdateRequirements(AnimalRequirement requirement)
        {
            ValidateRequirement(requirement);

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE tbl_AnimalRequirements
                    SET RequiresFencedYard = @RequiresFencedYard,
                        GoodWithChildren = @GoodWithChildren,
                        GoodWithOtherPets = @GoodWithOtherPets,
                        MinimumExperience = @MinimumExperience,
                        RequirementNotes = @RequirementNotes,
                        RequirementsVerified = @RequirementsVerified
                    WHERE AnimalID = @AnimalID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddRequirementParameters(command, requirement);

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Validate requirement data.
        private void ValidateRequirement(AnimalRequirement requirement)
        {
            if (requirement == null)
                throw new ArgumentNullException(nameof(requirement));

            if (requirement.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (!string.IsNullOrWhiteSpace(
                requirement.MinimumExperience))
            {
                string experience =
                    requirement.MinimumExperience.Trim();

                if (!experience.Equals(
                        "Beginner",
                        StringComparison.OrdinalIgnoreCase) &&
                    !experience.Equals(
                        "Intermediate",
                        StringComparison.OrdinalIgnoreCase) &&
                    !experience.Equals(
                        "Experienced",
                        StringComparison.OrdinalIgnoreCase))
                {
                    throw new ArgumentException(
                        "Invalid minimum experience value.");
                }
            }

            if (requirement.RequirementNotes != null &&
                requirement.RequirementNotes.Length > 1000)
            {
                throw new ArgumentException(
                    "Requirement notes cannot exceed 1000 characters.");
            }
        }

        // Add SQL parameters.
        private void AddRequirementParameters(
            SqlCommand command,
            AnimalRequirement requirement)
        {
            command.Parameters.Add(
                "@AnimalID", SqlDbType.Int).Value =
                requirement.AnimalID;

            command.Parameters.Add(
                "@RequiresFencedYard", SqlDbType.Bit).Value =
                requirement.RequiresFencedYard;

            command.Parameters.Add(
                "@GoodWithChildren", SqlDbType.Bit).Value =
                requirement.GoodWithChildren.HasValue
                ? (object)requirement.GoodWithChildren.Value
                : DBNull.Value;

            command.Parameters.Add(
                "@GoodWithOtherPets", SqlDbType.Bit).Value =
                requirement.GoodWithOtherPets.HasValue
                ? (object)requirement.GoodWithOtherPets.Value
                : DBNull.Value;

            command.Parameters.Add(
                "@MinimumExperience", SqlDbType.NVarChar, 30).Value =
                string.IsNullOrWhiteSpace(requirement.MinimumExperience)
                ? (object)DBNull.Value
                : requirement.MinimumExperience.Trim();

            command.Parameters.Add(
                "@RequirementNotes", SqlDbType.NVarChar, 1000).Value =
                string.IsNullOrWhiteSpace(requirement.RequirementNotes)
                ? (object)DBNull.Value
                : requirement.RequirementNotes.Trim();

            command.Parameters.Add(
                "@RequirementsVerified", SqlDbType.Bit).Value =
                requirement.RequirementsVerified;
        }

        // Convert database record into an AnimalRequirement object.
        private AnimalRequirement ReadRequirement(SqlDataReader reader)
        {
            return new AnimalRequirement
            {
                AnimalID = Convert.ToInt32(reader["AnimalID"]),

                RequiresFencedYard =
                    Convert.ToBoolean(reader["RequiresFencedYard"]),

                GoodWithChildren =
                    reader["GoodWithChildren"] == DBNull.Value
                    ? (bool?)null
                    : Convert.ToBoolean(reader["GoodWithChildren"]),

                GoodWithOtherPets =
                    reader["GoodWithOtherPets"] == DBNull.Value
                    ? (bool?)null
                    : Convert.ToBoolean(reader["GoodWithOtherPets"]),

                MinimumExperience =
                    reader["MinimumExperience"] == DBNull.Value
                    ? null
                    : reader["MinimumExperience"].ToString(),

                RequirementNotes =
                    reader["RequirementNotes"] == DBNull.Value
                    ? null
                    : reader["RequirementNotes"].ToString(),

                RequirementsVerified =
                    Convert.ToBoolean(reader["RequirementsVerified"])
            };
        }
    }
}
