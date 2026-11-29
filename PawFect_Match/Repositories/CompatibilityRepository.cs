
using System;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class CompatibilityRepository
    {
        // Save the overall score and its individual details
        public int SaveCompatibilityResult(CompatibilityResult result)
        {
            if (result == null)
                throw new ArgumentNullException(nameof(result));

            if (result.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        string scoreQuery = @"
                            INSERT INTO tbl_ApplicationScores
                            (
                                ApplicationID,
                                TotalScore,
                                SafetyPassed,
                                SafetyNotes,
                                ScoreVersion,
                                CalculatedAt
                            )
                            VALUES
                            (
                                @ApplicationID,
                                @TotalScore,
                                @SafetyPassed,
                                @SafetyNotes,
                                @ScoreVersion,
                                @CalculatedAt
                            );

                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                        using (SqlCommand command =
                            new SqlCommand(scoreQuery, connection, transaction))
                        {
                            command.Parameters.Add(
                                "@ApplicationID", SqlDbType.Int).Value =
                                result.ApplicationID;

                            command.Parameters.Add(
                                "@TotalScore", SqlDbType.Decimal).Value =
                                result.TotalScore;

                            command.Parameters["@TotalScore"].Precision = 5;
                            command.Parameters["@TotalScore"].Scale = 2;

                            command.Parameters.Add(
                                "@SafetyPassed", SqlDbType.Bit).Value =
                                result.SafetyPassed;

                            command.Parameters.Add(
                                "@SafetyNotes", SqlDbType.NVarChar, -1).Value =
                                result.SafetyNotes ?? "";

                            command.Parameters.Add(
                                "@ScoreVersion", SqlDbType.NVarChar, 20).Value =
                                result.ScoreVersion ?? "1.0";

                            command.Parameters.Add(
                                "@CalculatedAt", SqlDbType.DateTime2).Value =
                                result.CalculatedAt;

                            result.ScoreID =
                                Convert.ToInt32(command.ExecuteScalar());
                        }

                        foreach (CompatibilityScoreDetail detail in result.Details)
                        {
                            string detailQuery = @"
                                INSERT INTO tbl_ApplicationScoreDetails
                                (
                                    ScoreID,
                                    CriterionName,
                                    Weight,
                                    MatchFactor,
                                    EarnedPoints
                                )
                                VALUES
                                (
                                    @ScoreID,
                                    @CriterionName,
                                    @Weight,
                                    @MatchFactor,
                                    @EarnedPoints
                                );

                                SELECT CAST(SCOPE_IDENTITY() AS INT);";

                            using (SqlCommand command =
                                new SqlCommand(detailQuery, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@ScoreID", SqlDbType.Int).Value =
                                    result.ScoreID;

                                command.Parameters.Add(
                                    "@CriterionName", SqlDbType.NVarChar, 100).Value =
                                    detail.CriterionName;

                                command.Parameters.Add(
                                    "@Weight", SqlDbType.Decimal).Value =
                                    detail.Weight;

                                command.Parameters["@Weight"].Precision = 5;
                                command.Parameters["@Weight"].Scale = 2;

                                command.Parameters.Add(
                                    "@MatchFactor", SqlDbType.Decimal).Value =
                                    detail.MatchFactor;

                                command.Parameters["@MatchFactor"].Precision = 5;
                                command.Parameters["@MatchFactor"].Scale = 2;

                                command.Parameters.Add(
                                    "@EarnedPoints", SqlDbType.Decimal).Value =
                                    detail.EarnedPoints;

                                command.Parameters["@EarnedPoints"].Precision = 5;
                                command.Parameters["@EarnedPoints"].Scale = 2;

                                detail.ScoreID = result.ScoreID;

                                detail.ScoreDetailID =
                                    Convert.ToInt32(command.ExecuteScalar());
                            }
                        }

                        transaction.Commit();

                        return result.ScoreID;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }


        // Retrieve a compatibility result using its ApplicationID
        public CompatibilityResult GetResultByApplicationID(int applicationID)
        {
            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            CompatibilityResult result = null;

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT ScoreID, ApplicationID, TotalScore,
                   SafetyPassed, SafetyNotes, ScoreVersion, CalculatedAt
            FROM tbl_ApplicationScores
            WHERE ApplicationID = @ApplicationID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@ApplicationID", SqlDbType.Int).Value = applicationID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            result = new CompatibilityResult();

                            result.ScoreID =
                                Convert.ToInt32(reader["ScoreID"]);

                            result.ApplicationID =
                                Convert.ToInt32(reader["ApplicationID"]);

                            result.TotalScore =
                                Convert.ToDecimal(reader["TotalScore"]);

                            result.SafetyPassed =
                                Convert.ToBoolean(reader["SafetyPassed"]);

                            result.SafetyNotes =
                                reader["SafetyNotes"].ToString();

                            result.ScoreVersion =
                                reader["ScoreVersion"].ToString();

                            result.CalculatedAt =
                                Convert.ToDateTime(reader["CalculatedAt"]);
                        }
                    }
                }
            }

            if (result != null)
            {
                result.Details = GetScoreDetails(result.ScoreID);
            }

            return result;
        }

        // Retrieve individual scoring details
        private List<CompatibilityScoreDetail> GetScoreDetails(int scoreID)
        {
            List<CompatibilityScoreDetail> details =
                new List<CompatibilityScoreDetail>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            SELECT ScoreDetailID, ScoreID, CriterionName,
                   Weight, MatchFactor, EarnedPoints
            FROM tbl_ApplicationScoreDetails
            WHERE ScoreID = @ScoreID
            ORDER BY ScoreDetailID";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@ScoreID", SqlDbType.Int).Value = scoreID;

                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CompatibilityScoreDetail detail =
                                new CompatibilityScoreDetail();

                            detail.ScoreDetailID =
                                Convert.ToInt32(reader["ScoreDetailID"]);

                            detail.ScoreID =
                                Convert.ToInt32(reader["ScoreID"]);

                            detail.CriterionName =
                                reader["CriterionName"].ToString();

                            detail.Weight =
                                Convert.ToDecimal(reader["Weight"]);

                            detail.MatchFactor =
                                Convert.ToDecimal(reader["MatchFactor"]);

                            detail.EarnedPoints =
                                Convert.ToDecimal(reader["EarnedPoints"]);

                            details.Add(detail);
                        }
                    }
                }
            }

            return details;
        }

    }
}
