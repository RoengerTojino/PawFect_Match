
using System;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AdoptionHistoryRepository
    {
        // Save adoption history using an existing transaction.
        public int AddAdoptionHistory(
            AdoptionHistory history,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (history == null)
                throw new ArgumentNullException(nameof(history));

            if (connection == null)
                throw new ArgumentNullException(nameof(connection));

            if (transaction == null)
                throw new ArgumentNullException(nameof(transaction));

            if (history.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (history.Notes != null && history.Notes.Length > 1000)
            {
                throw new ArgumentException(
                    "Adoption notes cannot exceed 1000 characters.");
            }

            if (connection.State != ConnectionState.Open ||
                transaction.Connection != connection)
            {
                throw new InvalidOperationException(
                    "The supplied connection and transaction are invalid.");
            }

            string query = @"
                INSERT INTO tbl_AdoptionHistory
                    (ApplicationID, AdoptionDate, Notes)
                VALUES
                    (@ApplicationID, @AdoptionDate, @Notes);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add(
                    "@ApplicationID", SqlDbType.Int).Value =
                    history.ApplicationID;

                command.Parameters.Add(
                    "@AdoptionDate", SqlDbType.Date).Value =
                    history.AdoptionDate.Date;

                command.Parameters.Add(
                    "@Notes", SqlDbType.NVarChar, 1000).Value =
                    history.Notes ?? "";

                int adoptionID =
                    Convert.ToInt32(command.ExecuteScalar());

                history.AdoptionID = adoptionID;

                return adoptionID;
            }
        }

        // Retrieve adoption history using an application ID.
        public AdoptionHistory GetHistoryByApplicationID(
            int applicationID)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                string query = @"
                    SELECT AdoptionID, ApplicationID, AdoptionDate, Notes
                    FROM tbl_AdoptionHistory
                    WHERE ApplicationID = @ApplicationID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value =
                        applicationID;

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new AdoptionHistory
                            {
                                AdoptionID = Convert.ToInt32(
                                    reader["AdoptionID"]),

                                ApplicationID = Convert.ToInt32(
                                    reader["ApplicationID"]),

                                AdoptionDate = Convert.ToDateTime(
                                    reader["AdoptionDate"]),

                                Notes = reader["Notes"] == DBNull.Value
                                    ? ""
                                    : reader["Notes"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}
