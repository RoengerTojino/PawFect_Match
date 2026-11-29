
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
        // Save a new adoption application
        public int AddApplication(AdoptionApplication application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO tbl_Applications
                    (AnimalID, AdopterID, SubmittedAt, Status, AdopterMessage)
                    VALUES
                    (@AnimalID, @AdopterID, @SubmittedAt, @Status, @AdopterMessage);

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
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
                        "@Status", SqlDbType.VarChar, 30).Value =
                        application.Status.ToString();

                    command.Parameters.Add(
                        "@AdopterMessage", SqlDbType.NVarChar, -1).Value =
                        application.AdopterMessage ?? "";

                    connection.Open();

                    int applicationID =
                        Convert.ToInt32(command.ExecuteScalar());

                    application.ApplicationID = applicationID;

                    return applicationID;
                }
            }
        }

        // Retrieve all applications submitted by an adopter
        public List<AdoptionApplication> GetApplicationsByAdopter(
            int adopterID)
        {
            if (adopterID <= 0)
                throw new ArgumentException("Invalid adopter ID.");

            List<AdoptionApplication> applications =
                new List<AdoptionApplication>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT ApplicationID, AnimalID, AdopterID,
                           SubmittedAt, Status, AdopterMessage,
                           ReviewedBy, ReviewedAt, ReviewNotes
                    FROM tbl_Applications
                    WHERE AdopterID = @AdopterID
                    ORDER BY SubmittedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AdopterID", SqlDbType.Int).Value = adopterID;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(
                                ReadApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }

        // Retrieve all applications for administrator review
        public List<AdoptionApplication> GetAllApplications()
        {
            List<AdoptionApplication> applications =
                new List<AdoptionApplication>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT ApplicationID, AnimalID, AdopterID,
                           SubmittedAt, Status, AdopterMessage,
                           ReviewedBy, ReviewedAt, ReviewNotes
                    FROM tbl_Applications
                    ORDER BY SubmittedAt DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            applications.Add(
                                ReadApplication(reader));
                        }
                    }
                }
            }

            return applications;
        }

        // Convert a database row into an AdoptionApplication object
        private AdoptionApplication ReadApplication(
            SqlDataReader reader)
        {
            AdoptionApplication application =
                new AdoptionApplication();

            application.ApplicationID =
                Convert.ToInt32(reader["ApplicationID"]);

            application.AnimalID =
                Convert.ToInt32(reader["AnimalID"]);

            application.AdopterID =
                Convert.ToInt32(reader["AdopterID"]);

            application.SubmittedAt =
                Convert.ToDateTime(reader["SubmittedAt"]);

            ApplicationStatus status;

            if (Enum.TryParse(
                reader["Status"].ToString(),
                out status))
            {
                application.Status = status;
            }

            application.AdopterMessage =
                reader["AdopterMessage"] == DBNull.Value
                ? ""
                : reader["AdopterMessage"].ToString();

            application.ReviewedBy =
                reader["ReviewedBy"] == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(reader["ReviewedBy"]);

            application.ReviewedAt =
                reader["ReviewedAt"] == DBNull.Value
                ? (DateTime?)null
                : Convert.ToDateTime(reader["ReviewedAt"]);

            application.ReviewNotes =
                reader["ReviewNotes"] == DBNull.Value
                ? ""
                : reader["ReviewNotes"].ToString();

            return application;
        }

        // Check whether an application is approved within a transaction
        public bool IsApplicationApproved(
            int applicationID,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            string query = @"
                SELECT COUNT(1)
                FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
                WHERE ApplicationID = @ApplicationID
                AND Status = 'Approved'";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add(
                    "@ApplicationID", SqlDbType.Int).Value =
                    applicationID;

                int count = Convert.ToInt32(command.ExecuteScalar());

                return count > 0;
            }
        }

        // Update an application's status
        public bool UpdateApplicationStatus(
            int applicationID,
            ApplicationStatus status)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (!Enum.IsDefined(typeof(ApplicationStatus), status))
                throw new ArgumentException("Invalid application status.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE tbl_Applications
                    SET Status = @Status
                    WHERE ApplicationID = @ApplicationID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Status", SqlDbType.VarChar, 30).Value =
                        status.ToString();

                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value =
                        applicationID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Save an administrator's application review
        public bool ReviewApplication(
            int applicationID,
            int adminUserID,
            ApplicationStatus status,
            string reviewNotes)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (adminUserID <= 0)
                throw new ArgumentException("Invalid administrator ID.");

            if (status != ApplicationStatus.Approved &&
                status != ApplicationStatus.Rejected)
            {
                throw new ArgumentException("Invalid review status.");
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    UPDATE tbl_Applications
                    SET Status = @Status,
                        ReviewedBy = @ReviewedBy,
                        ReviewedAt = @ReviewedAt,
                        ReviewNotes = @ReviewNotes
                    WHERE ApplicationID = @ApplicationID
                    AND Status IN ('Submitted', 'UnderReview')";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@Status", SqlDbType.VarChar, 30).Value =
                        status.ToString();

                    command.Parameters.Add(
                        "@ReviewedBy", SqlDbType.Int).Value =
                        adminUserID;

                    command.Parameters.Add(
                        "@ReviewedAt", SqlDbType.DateTime2).Value =
                        DateTime.Now;

                    command.Parameters.Add(
                        "@ReviewNotes", SqlDbType.NVarChar, -1).Value =
                        reviewNotes ?? "";

                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value =
                        applicationID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}
