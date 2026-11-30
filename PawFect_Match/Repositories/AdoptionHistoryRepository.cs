
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class AdoptionHistoryRepository
    {
        public int AddAdoptionHistory(
            AdoptionHistory history,
            SqlConnection connection,
            SqlTransaction transaction)
        {
            if (history == null)
                throw new ArgumentNullException(nameof(history));

            if (connection == null || transaction == null)
                throw new ArgumentNullException("Connection or transaction is missing.");

            if (history.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            string query = @"
                INSERT INTO tbl_AdoptionHistory
                    (ApplicationID, AdoptionDate, Notes)
                VALUES
                    (@ApplicationID, @AdoptionDate, @Notes);

                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using (SqlCommand command =
                new SqlCommand(query, connection, transaction))
            {
                command.Parameters.Add("@ApplicationID", SqlDbType.Int).Value =
                    history.ApplicationID;

                command.Parameters.Add("@AdoptionDate", SqlDbType.Date).Value =
                    history.AdoptionDate.Date;

                command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000).Value =
                    history.Notes ?? "";

                int adoptionID = Convert.ToInt32(command.ExecuteScalar());
                history.AdoptionID = adoptionID;

                return adoptionID;
            }
        }

        public AdoptionHistory GetHistoryByApplicationID(int applicationID)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT AdoptionID, ApplicationID, AdoptionDate, Notes
                    FROM tbl_AdoptionHistory
                    WHERE ApplicationID = @ApplicationID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.Add("@ApplicationID", SqlDbType.Int).Value =
                        applicationID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new AdoptionHistory
                            {
                                AdoptionID = Convert.ToInt32(reader["AdoptionID"]),
                                ApplicationID = Convert.ToInt32(reader["ApplicationID"]),
                                AdoptionDate = Convert.ToDateTime(reader["AdoptionDate"]),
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

        public List<AdoptionHistory> GetAllAdoptionHistory()
        {
            return GetHistory("WHERE 1 = 1", 0);
        }

        public List<AdoptionHistory> GetAdoptionHistoryByAdopter(int adopterID)
        {
            if (adopterID <= 0)
                throw new ArgumentException("Invalid adopter ID.");

            return GetHistory("WHERE app.AdopterID = @AdopterID", adopterID);
        }

        private List<AdoptionHistory> GetHistory(
            string filter,
            int adopterID)
        {
            List<AdoptionHistory> historyList =
                new List<AdoptionHistory>();

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT
                        h.AdoptionID,
                        h.ApplicationID,
                        h.AdoptionDate,
                        h.Notes,
                        a.Name AS AnimalName,
                        a.Species,
                        ad.FullName AS AdopterName,
                        app.SubmittedAt,
                        app.ReviewedAt,
                        app.ReviewNotes
                    FROM tbl_AdoptionHistory h
                    INNER JOIN tbl_Applications app
                        ON h.ApplicationID = app.ApplicationID
                    INNER JOIN tbl_Animals a
                        ON app.AnimalID = a.AnimalID
                    INNER JOIN tbl_Adopters ad
                        ON app.AdopterID = ad.AdopterID
                    " + filter + @"
                    ORDER BY h.AdoptionDate DESC, h.AdoptionID DESC";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (adopterID > 0)
                    {
                        command.Parameters.Add("@AdopterID", SqlDbType.Int).Value =
                            adopterID;
                    }

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            historyList.Add(new AdoptionHistory
                            {
                                AdoptionID = Convert.ToInt32(reader["AdoptionID"]),
                                ApplicationID = Convert.ToInt32(reader["ApplicationID"]),
                                AdoptionDate = Convert.ToDateTime(reader["AdoptionDate"]),
                                Notes = reader["Notes"] == DBNull.Value
                                    ? ""
                                    : reader["Notes"].ToString(),
                                AnimalName = reader["AnimalName"].ToString(),
                                Species = reader["Species"].ToString(),
                                AdopterName = reader["AdopterName"].ToString(),
                                SubmittedAt = reader["SubmittedAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["SubmittedAt"]),
                                ReviewedAt = reader["ReviewedAt"] == DBNull.Value
                                    ? (DateTime?)null
                                    : Convert.ToDateTime(reader["ReviewedAt"]),
                                ReviewNotes = reader["ReviewNotes"] == DBNull.Value
                                    ? ""
                                    : reader["ReviewNotes"].ToString()
                            });
                        }
                    }
                }
            }

            return historyList;
        }
    }
}
