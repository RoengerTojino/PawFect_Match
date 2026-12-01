
using System;
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using PawFect_Match.Helpers;

namespace PawFect_Match.Services
{
    public class MedicalRecordService
    {
        private readonly MedicalRecordRepository _medicalRecordRepository;
        private readonly AuthorizationService _authorizationService;

        public MedicalRecordService()
        {
            _medicalRecordRepository = new MedicalRecordRepository();
            _authorizationService = new AuthorizationService();
        }

        // Add a medical record for an animal.
        public int AddMedicalRecord(MedicalRecord record)
        {
            // Only administrators can add medical records.
            _authorizationService.RequireAdmin();

            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (string.IsNullOrWhiteSpace(record.RecordType))
                throw new ArgumentException("Record type is required.");

            if (record.RecordType.Trim().Length > 40)
                throw new ArgumentException(
                    "Record type cannot exceed 40 characters.");

            if (string.IsNullOrWhiteSpace(record.Description))
                throw new ArgumentException(
                    "Medical record description is required.");

            if (record.Description.Trim().Length > 1000)
                throw new ArgumentException(
                    "Medical record description cannot exceed 1000 characters.");

            if (record.RecordDate.Date > DateTime.Today)
                throw new ArgumentException(
                    "Record date cannot be in the future.");

            if (record.NextDueDate.HasValue &&
                record.NextDueDate.Value.Date < record.RecordDate.Date)
            {
                throw new ArgumentException(
                    "Next due date cannot be earlier than the record date.");
            }

            // Use the authenticated administrator's ID.
            record.CreatedBy = SessionContext.CurrentUser.UserID;

            record.RecordType = record.RecordType.Trim();
            record.Description = record.Description.Trim();
            record.IsArchived = false;

            return _medicalRecordRepository.AddMedicalRecord(record);
        }

        // Update an existing medical record.
        public void UpdateMedicalRecord(MedicalRecord record)
        {
            _authorizationService.RequireAdmin();

            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.MedicalRecordID <= 0)
                throw new ArgumentException("Invalid medical record ID.");

            ValidateMedicalRecord(record);

            bool updated =
                _medicalRecordRepository.UpdateMedicalRecord(record);

            if (!updated)
                throw new InvalidOperationException(
                    "Medical record could not be updated.");
        }

        // Archive a medical record.
        public void ArchiveMedicalRecord(int recordID)
        {
            _authorizationService.RequireAdmin();

            if (recordID <= 0)
                throw new ArgumentException("Invalid medical record ID.");

            bool archived =
                _medicalRecordRepository.ArchiveMedicalRecord(recordID);

            if (!archived)
                throw new InvalidOperationException(
                    "Medical record could not be archived.");
        }

        // Validate medical record information.
        private void ValidateMedicalRecord(MedicalRecord record)
        {
            if (string.IsNullOrWhiteSpace(record.RecordType))
                throw new ArgumentException("Record type is required.");

            if (record.RecordType.Trim().Length > 40)
                throw new ArgumentException(
                    "Record type cannot exceed 40 characters.");

            if (string.IsNullOrWhiteSpace(record.Description))
                throw new ArgumentException(
                    "Medical record description is required.");

            if (record.Description.Trim().Length > 1000)
                throw new ArgumentException(
                    "Description cannot exceed 1000 characters.");

            if (record.RecordDate.Date > DateTime.Today)
                throw new ArgumentException(
                    "Record date cannot be in the future.");

            if (record.NextDueDate.HasValue &&
                record.NextDueDate.Value.Date < record.RecordDate.Date)
                throw new ArgumentException(
                    "Next due date cannot be earlier than the record date.");
        }

        // Retrieve an animal's medical records.
        public List<MedicalRecord> GetMedicalRecords(int animalID)
        {
            _authorizationService.RequireLogin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _medicalRecordRepository.GetRecordsByAnimalID(animalID);
        }
    }
}
