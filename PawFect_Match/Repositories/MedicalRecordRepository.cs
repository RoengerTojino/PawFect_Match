
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Models;

namespace PawFect_Match.Repositories
{
    public class MedicalRecordRepository
    {
        // Retrieve all active medical records of an animal.
        public List<MedicalRecord> GetRecordsByAnimalID(int animalID)
        {
            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            List<MedicalRecord> records =
                new List<MedicalRecord>();

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    SELECT MedicalRecordID, AnimalID,
                           RecordType, Description,
                           RecordDate, NextDueDate,
                           CreatedBy, IsArchived
                    FROM tbl_MedicalRecords
                    WHERE AnimalID = @AnimalID
                    AND IsArchived = 0
                    ORDER BY RecordDate DESC";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value = animalID;

                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MedicalRecord record =
                                new MedicalRecord
                                {
                                    MedicalRecordID =
                                        Convert.ToInt32(reader["MedicalRecordID"]),

                                    AnimalID =
                                        Convert.ToInt32(reader["AnimalID"]),

                                    RecordType =
                                        reader["RecordType"].ToString(),

                                    Description =
                                        reader["Description"].ToString(),

                                    RecordDate =
                                        Convert.ToDateTime(reader["RecordDate"]),

                                    NextDueDate =
                                        reader["NextDueDate"] == DBNull.Value
                                        ? (DateTime?)null
                                        : Convert.ToDateTime(reader["NextDueDate"]),

                                    CreatedBy =
                                        Convert.ToInt32(reader["CreatedBy"]),

                                    IsArchived =
                                        Convert.ToBoolean(reader["IsArchived"])
                                };

                            records.Add(record);
                        }
                    }
                }
            }

            return records;
        }

        // Update an existing medical record.
        public bool UpdateMedicalRecord(MedicalRecord record)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.MedicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            UPDATE tbl_MedicalRecords
            SET RecordType = @RecordType,
                Description = @Description,
                RecordDate = @RecordDate,
                NextDueDate = @NextDueDate
            WHERE MedicalRecordID = @MedicalRecordID
            AND IsArchived = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@RecordType", SqlDbType.NVarChar, 40).Value =
                        record.RecordType.Trim();

                    command.Parameters.Add(
                        "@Description", SqlDbType.NVarChar, 1000).Value =
                        record.Description.Trim();

                    command.Parameters.Add(
                        "@RecordDate", SqlDbType.Date).Value =
                        record.RecordDate.Date;

                    command.Parameters.Add(
                        "@NextDueDate", SqlDbType.Date).Value =
                        record.NextDueDate.HasValue
                        ? (object)record.NextDueDate.Value.Date
                        : DBNull.Value;

                    command.Parameters.Add(
                        "@MedicalRecordID", SqlDbType.Int).Value =
                        record.MedicalRecordID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Archive a medical record.
        public bool ArchiveMedicalRecord(int recordID)
        {
            if (recordID <= 0)
                throw new ArgumentException("Invalid medical record ID.");

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
            UPDATE tbl_MedicalRecords
            SET IsArchived = 1
            WHERE MedicalRecordID = @RecordID
            AND IsArchived = 0";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@RecordID", SqlDbType.Int).Value = recordID;

                    connection.Open();

                    return command.ExecuteNonQuery() > 0;
                }
            }
        }

        // Add a new medical record.
        public int AddMedicalRecord(MedicalRecord record)
        {
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (record.CreatedBy <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(record.RecordType) ||
                record.RecordType.Trim().Length > 40)
            {
                throw new ArgumentException(
                    "Record type is required and cannot exceed 40 characters.");
            }

            if (string.IsNullOrWhiteSpace(record.Description) ||
                record.Description.Trim().Length > 1000)
            {
                throw new ArgumentException(
                    "Description is required and cannot exceed 1000 characters.");
            }

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                string query = @"
                    INSERT INTO tbl_MedicalRecords
                    (
                        AnimalID, RecordType, Description,
                        RecordDate, NextDueDate, CreatedBy, IsArchived
                    )
                    VALUES
                    (
                        @AnimalID, @RecordType, @Description,
                        @RecordDate, @NextDueDate, @CreatedBy, @IsArchived
                    );

                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@AnimalID", SqlDbType.Int).Value =
                        record.AnimalID;

                    command.Parameters.Add(
                        "@RecordType", SqlDbType.NVarChar, 40).Value =
                        record.RecordType.Trim();

                    command.Parameters.Add(
                        "@Description", SqlDbType.NVarChar, 1000).Value =
                        record.Description.Trim();

                    command.Parameters.Add(
                        "@RecordDate", SqlDbType.Date).Value =
                        record.RecordDate.Date;

                    command.Parameters.Add(
                        "@NextDueDate", SqlDbType.Date).Value =
                        record.NextDueDate.HasValue
                        ? (object)record.NextDueDate.Value.Date
                        : DBNull.Value;

                    command.Parameters.Add(
                        "@CreatedBy", SqlDbType.Int).Value =
                        record.CreatedBy;

                    command.Parameters.Add(
                        "@IsArchived", SqlDbType.Bit).Value =
                        record.IsArchived;

                    connection.Open();

                    int recordID =
                        Convert.ToInt32(command.ExecuteScalar());

                    record.MedicalRecordID = recordID;

                    return recordID;
                }
            }
        }
    }
}
