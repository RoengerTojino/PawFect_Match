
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

        // Add a medical record for an animal
        public int AddMedicalRecord(
            MedicalRecord record,
            int currentUserID)
        {
            // Only administrators can add medical records
            _authorizationService.RequireAdmin();

            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (string.IsNullOrWhiteSpace(record.RecordType))
                throw new ArgumentException("Record type is required.");

            if (string.IsNullOrWhiteSpace(record.Description))
                throw new ArgumentException("Medical record description is required.");

            if (record.RecordDate > DateTime.Now)
                throw new ArgumentException("Record date cannot be in the future.");

            if (currentUserID <= 0)
                throw new ArgumentException("Invalid user ID.");

            record.RecordType = record.RecordType.Trim();
            record.Description = record.Description.Trim();
            record.CreatedBy = currentUserID;
            record.IsArchived = false;

            return _medicalRecordRepository.AddMedicalRecord(record);
        }

        // Retrieve an animal's medical records
        public List<MedicalRecord> GetMedicalRecords(int animalID)
        {
            _authorizationService.RequireLogin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _medicalRecordRepository.GetRecordsByAnimalID(animalID);
        }
    }
}
