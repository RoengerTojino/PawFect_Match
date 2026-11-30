
using System;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AdopterRepository
    {
        // Save a new adopter profile.
        public int AddAdopterProfile(Adopter adopter)
        {
            ValidateAdopter(adopter);

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO tbl_Adopters
                    (
                        UserID, FullName, Phone, Address,
                        PreferredAnimal, PreferredSize, HomeType,
                        HasYard, HasFencedYard, ActivityLevel,
                        HasOtherPets, OtherPetDetails,
                        HasChildren, ChildrenAgeGroup, ExperienceLevel
                    )
                    VALUES
                    (
                        @UserID, @FullName, @Phone, @Address,
                        @PreferredAnimal, @PreferredSize, @HomeType,
                        @HasYard, @HasFencedYard, @ActivityLevel,
                        @HasOtherPets, @OtherPetDetails,
                        @HasChildren, @ChildrenAgeGroup, @ExperienceLevel
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddAdopterParameters(command, adopter);

                    connection.Open();

                    int adopterID =
                        Convert.ToInt32(command.ExecuteScalar());

                    adopter.AdopterID = adopterID;

                    return adopterID;
                }
            }
        }

        // Retrieve an adopter profile using UserID.
        public Adopter GetAdopterByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT AdopterID, UserID, FullName, Phone, Address,
                           PreferredAnimal, PreferredSize, HomeType,
                           HasYard, HasFencedYard, ActivityLevel,
                           HasOtherPets, OtherPetDetails,
                           HasChildren, ChildrenAgeGroup, ExperienceLevel
                    FROM tbl_Adopters
                    WHERE UserID = @UserID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@UserID", SqlDbType.Int).Value = userID;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        Adopter adopter = new Adopter();

                        adopter.AdopterID =
                            Convert.ToInt32(reader["AdopterID"]);

                        adopter.UserID =
                            Convert.ToInt32(reader["UserID"]);

                        adopter.FullName =
                            reader["FullName"].ToString();

                        adopter.Phone =
                            reader["Phone"] == DBNull.Value
                            ? ""
                            : reader["Phone"].ToString();

                        adopter.Address =
                            reader["Address"] == DBNull.Value
                            ? ""
                            : reader["Address"].ToString();

                        adopter.PreferredAnimal =
                            reader["PreferredAnimal"].ToString();

                        adopter.PreferredSize =
                            reader["PreferredSize"].ToString();

                        adopter.HomeType =
                            reader["HomeType"].ToString();

                        adopter.HasYard =
                            Convert.ToBoolean(reader["HasYard"]);

                        adopter.HasFencedYard =
                            Convert.ToBoolean(reader["HasFencedYard"]);

                        adopter.ActivityLevel =
                            reader["ActivityLevel"].ToString();

                        adopter.HasOtherPets =
                            Convert.ToBoolean(reader["HasOtherPets"]);

                        adopter.OtherPetDetails =
                            reader["OtherPetDetails"] == DBNull.Value
                            ? ""
                            : reader["OtherPetDetails"].ToString();

                        adopter.HasChildren =
                            Convert.ToBoolean(reader["HasChildren"]);

                        adopter.ChildrenAgeGroup =
                            reader["ChildrenAgeGroup"] == DBNull.Value
                            ? ""
                            : reader["ChildrenAgeGroup"].ToString();

                        adopter.ExperienceLevel =
                            reader["ExperienceLevel"].ToString();

                        return adopter;
                    }
                }
            }
        }

        // Save an adopter profile using an existing SQL transaction.
        public int AddAdopterProfile(
            Adopter adopter,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            ValidateAdopter(adopter);

            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (transaction.Connection != connection)
                throw new ArgumentException(
                    "The transaction does not belong to the supplied connection.");

            string query = @"
                INSERT INTO tbl_Adopters
                (
                    UserID, FullName, Phone, Address,
                    PreferredAnimal, PreferredSize, HomeType,
                    HasYard, HasFencedYard, ActivityLevel,
                    HasOtherPets, OtherPetDetails,
                    HasChildren, ChildrenAgeGroup, ExperienceLevel
                )
                VALUES
                (
                    @UserID, @FullName, @Phone, @Address,
                    @PreferredAnimal, @PreferredSize, @HomeType,
                    @HasYard, @HasFencedYard, @ActivityLevel,
                    @HasOtherPets, @OtherPetDetails,
                    @HasChildren, @ChildrenAgeGroup, @ExperienceLevel
                );

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                AddAdopterParameters(command, adopter);

                int adopterID =
                    Convert.ToInt32(command.ExecuteScalar());

                adopter.AdopterID = adopterID;

                return adopterID;
            }
        }

        // Update an existing adopter profile.
        public bool UpdateAdopterProfile(Adopter adopter)
        {
            ValidateAdopter(adopter);

            if (adopter.AdopterID <= 0)
                throw new ArgumentException("Invalid adopter ID.");

            string query = @"
                UPDATE tbl_Adopters
                SET FullName = @FullName,
                    Phone = @Phone,
                    Address = @Address,
                    PreferredAnimal = @PreferredAnimal,
                    PreferredSize = @PreferredSize,
                    HomeType = @HomeType,
                    HasYard = @HasYard,
                    HasFencedYard = @HasFencedYard,
                    ActivityLevel = @ActivityLevel,
                    HasOtherPets = @HasOtherPets,
                    OtherPetDetails = @OtherPetDetails,
                    HasChildren = @HasChildren,
                    ChildrenAgeGroup = @ChildrenAgeGroup,
                    ExperienceLevel = @ExperienceLevel
                WHERE AdopterID = @AdopterID
                AND UserID = @UserID";

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    AddAdopterParameters(command, adopter);

                    command.Parameters.Add(
                        "@AdopterID", SqlDbType.Int).Value =
                        adopter.AdopterID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Validate required adopter information.
        private void ValidateAdopter(Adopter adopter)
        {
            if (adopter == null)
                throw new ArgumentNullException(nameof(adopter));

            if (adopter.UserID <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(adopter.FullName))
                throw new ArgumentException("Full name is required.");

            if (adopter.FullName.Trim().Length > 120)
                throw new ArgumentException(
                    "Full name cannot exceed 120 characters.");

            if (string.IsNullOrWhiteSpace(adopter.PreferredAnimal) ||
                adopter.PreferredAnimal.Trim().Length > 20)
                throw new ArgumentException("Invalid preferred animal.");

            if (string.IsNullOrWhiteSpace(adopter.PreferredSize) ||
                adopter.PreferredSize.Trim().Length > 20)
                throw new ArgumentException("Invalid preferred size.");

            if (string.IsNullOrWhiteSpace(adopter.HomeType) ||
                adopter.HomeType.Trim().Length > 30)
                throw new ArgumentException("Invalid home type.");

            if (string.IsNullOrWhiteSpace(adopter.ActivityLevel) ||
                adopter.ActivityLevel.Trim().Length > 20)
                throw new ArgumentException("Invalid activity level.");

            if (string.IsNullOrWhiteSpace(adopter.ExperienceLevel) ||
                adopter.ExperienceLevel.Trim().Length > 30)
                throw new ArgumentException("Invalid experience level.");

            if (adopter.Phone != null && adopter.Phone.Trim().Length > 30)
                throw new ArgumentException("Phone cannot exceed 30 characters.");

            if (adopter.Address != null && adopter.Address.Trim().Length > 300)
                throw new ArgumentException("Address cannot exceed 300 characters.");

            if (adopter.OtherPetDetails != null &&
                adopter.OtherPetDetails.Trim().Length > 500)
                throw new ArgumentException(
                    "Other pet details cannot exceed 500 characters.");

            if (adopter.ChildrenAgeGroup != null &&
                adopter.ChildrenAgeGroup.Trim().Length > 50)
                throw new ArgumentException(
                    "Children age group cannot exceed 50 characters.");

            if (adopter.HasFencedYard && !adopter.HasYard)
                throw new ArgumentException(
                    "A fenced yard requires the adopter to have a yard.");

            if (!adopter.HasOtherPets)
                adopter.OtherPetDetails = null;

            if (!adopter.HasChildren)
                adopter.ChildrenAgeGroup = null;

            adopter.FullName = adopter.FullName.Trim();
            adopter.PreferredAnimal = adopter.PreferredAnimal.Trim();
            adopter.PreferredSize = adopter.PreferredSize.Trim();
            adopter.HomeType = adopter.HomeType.Trim();
            adopter.ActivityLevel = adopter.ActivityLevel.Trim();
            adopter.ExperienceLevel = adopter.ExperienceLevel.Trim();
        }

        // Shared SQL parameter configuration.
        private void AddAdopterParameters(
            SqlCommand command,
            Adopter adopter)
        {
            command.Parameters.Add(
                "@UserID", SqlDbType.Int).Value =
                adopter.UserID;

            command.Parameters.Add(
                "@FullName", SqlDbType.NVarChar, 120).Value =
                adopter.FullName;

            command.Parameters.Add(
                "@Phone", SqlDbType.NVarChar, 30).Value =
                NormalizeOptional(adopter.Phone);

            command.Parameters.Add(
                "@Address", SqlDbType.NVarChar, 300).Value =
                NormalizeOptional(adopter.Address);

            command.Parameters.Add(
                "@PreferredAnimal", SqlDbType.NVarChar, 20).Value =
                adopter.PreferredAnimal;

            command.Parameters.Add(
                "@PreferredSize", SqlDbType.NVarChar, 20).Value =
                adopter.PreferredSize;

            command.Parameters.Add(
                "@HomeType", SqlDbType.NVarChar, 30).Value =
                adopter.HomeType;

            command.Parameters.Add(
                "@HasYard", SqlDbType.Bit).Value =
                adopter.HasYard;

            command.Parameters.Add(
                "@HasFencedYard", SqlDbType.Bit).Value =
                adopter.HasFencedYard;

            command.Parameters.Add(
                "@ActivityLevel", SqlDbType.NVarChar, 20).Value =
                adopter.ActivityLevel;

            command.Parameters.Add(
                "@HasOtherPets", SqlDbType.Bit).Value =
                adopter.HasOtherPets;

            command.Parameters.Add(
                "@OtherPetDetails", SqlDbType.NVarChar, 500).Value =
                NormalizeOptional(adopter.OtherPetDetails);

            command.Parameters.Add(
                "@HasChildren", SqlDbType.Bit).Value =
                adopter.HasChildren;

            command.Parameters.Add(
                "@ChildrenAgeGroup", SqlDbType.NVarChar, 50).Value =
                NormalizeOptional(adopter.ChildrenAgeGroup);

            command.Parameters.Add(
                "@ExperienceLevel", SqlDbType.NVarChar, 30).Value =
                adopter.ExperienceLevel;
        }

        // Convert blank optional strings into SQL NULL.
        private object NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
    }
}
