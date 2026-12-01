
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class ApplicationRepository
    {
        // Add a new application.
        public int AddApplication(AdoptionApplication application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            if (application.AnimalID <= 0 || application.AdopterID <= 0)
                throw new ArgumentException("Invalid application information.");

            if (application.Status != ApplicationStatus.Submitted)
                throw new ArgumentException("New applications must be Submitted.");

            if (application.AdopterMessage != null &&
                application.AdopterMessage.Length > 1000)
                throw new ArgumentException("Adopter message is too long.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string checkQuery = @"
                            SELECT Status
                            FROM tbl_Animals WITH (UPDLOCK, HOLDLOCK)
                            WHERE AnimalID = @AnimalID
                            AND IsArchived = 0";

                        string animalStatus;

                        using (SqlCommand command =
                            new SqlCommand(checkQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@AnimalID", SqlDbType.Int).Value =
                                application.AnimalID;

                            object result = command.ExecuteScalar();

                            animalStatus = result == null ||
                                result == DBNull.Value
                                ? null
                                : result.ToString();
                        }

                        if (!string.Equals(
                            animalStatus, "Available",
                            StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "This animal is not available.");
                        }

                        string duplicateQuery = @"
                            SELECT COUNT(1)
                            FROM tbl_Applications
                            WHERE AnimalID = @AnimalID
                            AND AdopterID = @AdopterID
                            AND Status IN
                                ('Submitted', 'UnderReview', 'Approved')";

                        using (SqlCommand command =
                            new SqlCommand(duplicateQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@AnimalID", SqlDbType.Int).Value =
                                application.AnimalID;

                            command.Parameters.Add(
                                "@AdopterID", SqlDbType.Int).Value =
                                application.AdopterID;

                            if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                            {
                                throw new InvalidOperationException(
                                    "An active application already exists.");
                            }
                        }

                        string insertQuery = @"
                            INSERT INTO tbl_Applications
                            (
                                AnimalID, AdopterID, SubmittedAt,
                                Status, AdopterMessage
                            )
                            VALUES
                            (
                                @AnimalID, @AdopterID, @SubmittedAt,
                                @Status, @AdopterMessage
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        int applicationID;

                        using (SqlCommand command =
                            new SqlCommand(insertQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@AnimalID", SqlDbType.Int).Value =
                                application.AnimalID;

                            command.Parameters.Add(
                                "@AdopterID", SqlDbType.Int).Value =
                                application.AdopterID;

                            command.Parameters.Add(
                                "@SubmittedAt", SqlDbType.DateTime2).Value =
                                application.SubmittedAt;

                            command.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 20).Value =
                                "Submitted";

                            command.Parameters.Add(
                                "@AdopterMessage", SqlDbType.NVarChar, 1000).Value =
                                string.IsNullOrWhiteSpace(application.AdopterMessage)
                                ? (object)DBNull.Value
                                : application.AdopterMessage.Trim();

                            applicationID = Convert.ToInt32(
                                command.ExecuteScalar());
                        }

                        transaction.Commit();
                        application.ApplicationID = applicationID;

                        return applicationID;
                    }
                    catch
                    {
                        try { transaction.Rollback(); }
                        catch { }
                        throw;
                    }
                }
            }
        }

        // Get applications belonging to one adopter.
        public List<AdoptionApplication> GetApplicationsByAdopter(int adopterID)
        {
            if (adopterID <= 0)
                throw new ArgumentException("Invalid adopter ID.");

            List<AdoptionApplication> applications =
                new List<AdoptionApplication>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT ApplicationID, AnimalID, AdopterID,
                           SubmittedAt, Status, AdopterMessage,
                           ReviewedBy, ReviewedAt, ReviewNotes
                    FROM tbl_Applications
                    WHERE AdopterID = @AdopterID
                    ORDER BY SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AdopterID", SqlDbType.Int).Value = adopterID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                            applications.Add(ReadApplication(reader));
                    }
                }
            }

            return applications;
        }

        // Get all applications for administrator review.
        public List<AdoptionApplication> GetAllApplications()
        {
            List<AdoptionApplication> applications =
                new List<AdoptionApplication>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT app.ApplicationID, app.AnimalID, app.AdopterID,
                   app.SubmittedAt, app.Status, app.AdopterMessage,
                   app.ReviewedBy, app.ReviewedAt, app.ReviewNotes,
                   ad.FullName AS AdopterName,
                   an.Name AS AnimalName
            FROM tbl_Applications app
            INNER JOIN tbl_Adopters ad
                ON app.AdopterID = ad.AdopterID
            INNER JOIN tbl_Animals an
                ON app.AnimalID = an.AnimalID
            ORDER BY app.SubmittedAt DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            AdoptionApplication application =
                                ReadApplication(reader);

                            application.AdopterName =
                                reader["AdopterName"].ToString();

                            application.AnimalName =
                                reader["AnimalName"].ToString();

                            applications.Add(application);
                        }
                    }
                }
            }

            return applications;
        }

        // Withdraw an application with database-level ownership protection.
        public bool WithdrawApplication(int applicationID, int adopterID)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (adopterID <= 0)
                throw new ArgumentException("Invalid adopter ID.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE tbl_Applications
                    SET Status = 'Withdrawn'
                    WHERE ApplicationID = @ApplicationID
                    AND AdopterID = @AdopterID
                    AND Status IN ('Submitted', 'UnderReview')";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value = applicationID;

                    command.Parameters.Add(
                        "@AdopterID", SqlDbType.Int).Value = adopterID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Approve or reject an application.
        // Prevents multiple approved applications for the same animal.
        public bool ReviewApplication(
            int applicationID,
            int adminUserID,
            ApplicationStatus newStatus,
            string reviewNotes)
        {
            if (applicationID <= 0 || adminUserID <= 0)
                throw new ArgumentException("Invalid review information.");

            if (newStatus != ApplicationStatus.Approved &&
                newStatus != ApplicationStatus.Rejected)
                throw new ArgumentException("Invalid review status.");

            if (string.IsNullOrWhiteSpace(reviewNotes) ||
                reviewNotes.Length > 1000)
                throw new ArgumentException("Invalid review notes.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Confirm that the reviewer is an active administrator.
                        string adminQuery = @"
                            SELECT COUNT(1)
                            FROM tbl_Users
                            WHERE UserID = @AdminUserID
                            AND Role = 'Admin'
                            AND IsActive = 1";

                        using (SqlCommand command =
                            new SqlCommand(adminQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@AdminUserID", SqlDbType.Int).Value = adminUserID;

                            if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                            {
                                throw new UnauthorizedAccessException(
                                    "Only an active administrator can review applications.");
                            }
                        }

                        // Lock the target application and retrieve its animal.
                        string applicationQuery = @"
                            SELECT AnimalID
                            FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
                            WHERE ApplicationID = @ApplicationID
                            AND Status IN ('Submitted', 'UnderReview')";

                        int animalID;

                        using (SqlCommand command =
                            new SqlCommand(applicationQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@ApplicationID", SqlDbType.Int).Value = applicationID;

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                            {
                                transaction.Commit();
                                return false;
                            }

                            animalID = Convert.ToInt32(result);
                        }

                        // Approval requires the animal to remain available.
                        if (newStatus == ApplicationStatus.Approved)
                        {
                            string animalQuery = @"
                                SELECT COUNT(1)
                                FROM tbl_Animals WITH (UPDLOCK, HOLDLOCK)
                                WHERE AnimalID = @AnimalID
                                AND Status = 'Available'
                                AND IsArchived = 0";

                            using (SqlCommand command =
                                new SqlCommand(animalQuery, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@AnimalID", SqlDbType.Int).Value = animalID;

                                if (Convert.ToInt32(command.ExecuteScalar()) == 0)
                                {
                                    throw new InvalidOperationException(
                                        "This animal is no longer available. " +
                                        "The application cannot be approved.");
                                }
                            }

                            // Check whether another application is already approved
                            // for this animal. Exclude the current application.
                            string approvedQuery = @"
                                SELECT COUNT(1)
                                FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
                                WHERE AnimalID = @AnimalID
                                AND ApplicationID <> @ApplicationID
                                AND Status = 'Approved'";

                            using (SqlCommand command =
                                new SqlCommand(approvedQuery, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@AnimalID", SqlDbType.Int).Value = animalID;

                                command.Parameters.Add(
                                    "@ApplicationID", SqlDbType.Int).Value = applicationID;

                                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                                {
                                    throw new InvalidOperationException(
                                        "Another application for this animal " +
                                        "has already been approved.");
                                }
                            }
                        }

                        // Update the application only after all checks pass.
                        string updateQuery = @"
                            UPDATE tbl_Applications
                            SET Status = @Status,
                                ReviewedBy = @AdminUserID,
                                ReviewedAt = @ReviewedAt,
                                ReviewNotes = @ReviewNotes
                            WHERE ApplicationID = @ApplicationID
                            AND Status IN ('Submitted', 'UnderReview')";

                        using (SqlCommand command =
                            new SqlCommand(updateQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@Status", SqlDbType.NVarChar, 20).Value =
                                newStatus == ApplicationStatus.Approved
                                ? "Approved"
                                : "Rejected";

                            command.Parameters.Add(
                                "@AdminUserID", SqlDbType.Int).Value = adminUserID;

                            command.Parameters.Add(
                                "@ReviewedAt", SqlDbType.DateTime2).Value =
                                DateTime.Now;

                            command.Parameters.Add(
                                "@ReviewNotes", SqlDbType.NVarChar, 1000).Value =
                                reviewNotes.Trim();

                            command.Parameters.Add(
                                "@ApplicationID", SqlDbType.Int).Value = applicationID;

                            bool updated = command.ExecuteNonQuery() > 0;

                            transaction.Commit();
                            return updated;
                        }
                    }
                    catch
                    {
                        try { transaction.Rollback(); }
                        catch { }
                        throw;
                    }
                }
            }
        }

        // Delete an application only if its compatibility score was not saved.
        public bool DeleteApplicationIfUnscored(int applicationID)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    DELETE FROM tbl_Applications
                    WHERE ApplicationID = @ApplicationID
                    AND Status = 'Submitted'
                    AND NOT EXISTS
                    (
                        SELECT 1
                        FROM tbl_ApplicationScores
                        WHERE ApplicationID = @ApplicationID
                    )";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value = applicationID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Convert a database row into an application object.
        private AdoptionApplication ReadApplication(SqlDataReader reader)
        {
            ApplicationStatus status;

            if (!Enum.TryParse(
                reader["Status"].ToString(),
                true,
                out status))
            {
                throw new InvalidOperationException(
                    "The database contains an invalid application status.");
            }

            return new AdoptionApplication
            {
                ApplicationID = Convert.ToInt32(reader["ApplicationID"]),
                AnimalID = Convert.ToInt32(reader["AnimalID"]),
                AdopterID = Convert.ToInt32(reader["AdopterID"]),
                SubmittedAt = Convert.ToDateTime(reader["SubmittedAt"]),
                Status = status,

                AdopterMessage = reader["AdopterMessage"] == DBNull.Value
                    ? ""
                    : reader["AdopterMessage"].ToString(),

                ReviewedBy = reader["ReviewedBy"] == DBNull.Value
                    ? (int?)null
                    : Convert.ToInt32(reader["ReviewedBy"]),

                ReviewedAt = reader["ReviewedAt"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["ReviewedAt"]),

                ReviewNotes = reader["ReviewNotes"] == DBNull.Value
                    ? ""
                    : reader["ReviewNotes"].ToString()
            };
        }
    }
}
