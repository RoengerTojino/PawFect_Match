
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class CompatibilityRepository
    {
        public int SaveCompatibilityResult(CompatibilityResult result)
        {
            ValidateCompatibilityResult(result);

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

                            SqlParameter totalScoreParameter =
                                command.Parameters.Add(
                                    "@TotalScore", SqlDbType.Decimal);

                            totalScoreParameter.Precision = 5;
                            totalScoreParameter.Scale = 2;
                            totalScoreParameter.Value = result.TotalScore;

                            command.Parameters.Add(
                                "@SafetyPassed", SqlDbType.Bit).Value =
                                result.SafetyPassed;

                            command.Parameters.Add(
                                "@SafetyNotes", SqlDbType.NVarChar, 1000).Value =
                                NormalizeOptional(result.SafetyNotes);

                            command.Parameters.Add(
                                "@ScoreVersion", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(result.ScoreVersion)
                                    ? "1.0"
                                    : result.ScoreVersion.Trim();

                            command.Parameters.Add(
                                "@CalculatedAt", SqlDbType.DateTime2).Value =
                                result.CalculatedAt;

                            result.ScoreID =
                                Convert.ToInt32(command.ExecuteScalar());
                        }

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

                        foreach (CompatibilityScoreDetail detail in result.Details)
                        {
                            using (SqlCommand command =
                                new SqlCommand(detailQuery, connection, transaction))
                            {
                                command.Parameters.Add(
                                    "@ScoreID", SqlDbType.Int).Value =
                                    result.ScoreID;

                                command.Parameters.Add(
                                    "@CriterionName", SqlDbType.NVarChar, 80).Value =
                                    detail.CriterionName.Trim();

                                SqlParameter weightParameter =
                                    command.Parameters.Add(
                                        "@Weight", SqlDbType.Decimal);

                                weightParameter.Precision = 5;
                                weightParameter.Scale = 2;
                                weightParameter.Value = detail.Weight;

                                SqlParameter matchFactorParameter =
                                    command.Parameters.Add(
                                        "@MatchFactor", SqlDbType.Decimal);

                                matchFactorParameter.Precision = 4;
                                matchFactorParameter.Scale = 3;
                                matchFactorParameter.Value = detail.MatchFactor;

                                SqlParameter earnedPointsParameter =
                                    command.Parameters.Add(
                                        "@EarnedPoints", SqlDbType.Decimal);

                                earnedPointsParameter.Precision = 6;
                                earnedPointsParameter.Scale = 2;
                                earnedPointsParameter.Value = detail.EarnedPoints;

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
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            // Preserve the original database error.
                        }

                        throw;
                    }
                }
            }
        }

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
                                reader["SafetyNotes"] == DBNull.Value
                                    ? ""
                                    : reader["SafetyNotes"].ToString();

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

        private void ValidateCompatibilityResult(
            CompatibilityResult result)
        {
            if (result == null)
                throw new ArgumentNullException(nameof(result));

            if (result.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (result.Details == null || result.Details.Count != 6)
                throw new ArgumentException(
                    "Exactly six scoring details are required.");

            if (result.TotalScore < 0 || result.TotalScore > 100)
                throw new ArgumentException(
                    "Total score must be between 0 and 100.");

            if (result.TotalScore != decimal.Round(result.TotalScore, 2))
                throw new ArgumentException(
                    "Total score cannot have more than two decimal places.");

            if (!result.SafetyPassed)
                throw new ArgumentException(
                    "A compatibility score cannot be saved when safety validation failed.");

            if (result.SafetyNotes != null &&
                result.SafetyNotes.Length > 1000)
                throw new ArgumentException(
                    "Safety notes cannot exceed 1000 characters.");

            if (string.IsNullOrWhiteSpace(result.ScoreVersion) ||
                result.ScoreVersion.Trim().Length > 20)
                throw new ArgumentException("Invalid score version.");

            decimal totalWeight = 0;
            decimal calculatedTotal = 0;

            foreach (CompatibilityScoreDetail detail in result.Details)
            {
                if (detail == null)
                    throw new ArgumentException(
                        "A score detail cannot be null.");

                if (string.IsNullOrWhiteSpace(detail.CriterionName) ||
                    detail.CriterionName.Trim().Length > 80)
                    throw new ArgumentException(
                        "Invalid scoring criterion name.");

                if (detail.Weight < 0 ||
                    detail.Weight > 100 ||
                    detail.Weight != decimal.Round(detail.Weight, 2))
                    throw new ArgumentException(
                        "Invalid scoring weight.");

                if (detail.MatchFactor < 0 ||
                    detail.MatchFactor > 1 ||
                    detail.MatchFactor != decimal.Round(detail.MatchFactor, 3))
                    throw new ArgumentException(
                        "Match factor must be between 0 and 1 with up to three decimal places.");

                decimal expectedPoints =
                    detail.Weight * detail.MatchFactor;

                if (detail.EarnedPoints != expectedPoints)
                    throw new ArgumentException(
                        "Earned points do not match weight multiplied by match factor.");

                if (detail.EarnedPoints !=
                    decimal.Round(detail.EarnedPoints, 2))
                    throw new ArgumentException(
                        "Earned points cannot have more than two decimal places.");

                totalWeight += detail.Weight;
                calculatedTotal += detail.EarnedPoints;
            }

            if (totalWeight != 100)
                throw new ArgumentException(
                    "The total scoring weight must equal 100.");

            if (calculatedTotal != result.TotalScore)
                throw new ArgumentException(
                    "Total score does not match the sum of earned points.");
        }

        private object NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? (object)DBNull.Value
                : value.Trim();
        }
    }
}
