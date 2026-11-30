
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class AdoptionService
    {
        private readonly AuthorizationService authorizationService;
        private readonly AnimalRepository animalRepository;
        private readonly AdoptionHistoryRepository historyRepository;
        private readonly AdopterRepository adopterRepository;

        public AdoptionService()
        {
            authorizationService = new AuthorizationService();
            animalRepository = new AnimalRepository();
            historyRepository = new AdoptionHistoryRepository();
            adopterRepository = new AdopterRepository();
        }

        // Admin: retrieve all adoption history.
        public List<AdoptionHistory> GetAllAdoptionHistory()
        {
            authorizationService.RequireAdmin();

            return historyRepository.GetAllAdoptionHistory();
        }

        // Adopter: retrieve only their own completed adoptions.
        public List<AdoptionHistory> GetMyAdoptionHistory()
        {
            authorizationService.RequireAdopter();

            Adopter adopter = adopterRepository.GetAdopterByUserID(
                SessionContext.CurrentUser.UserID);

            if (adopter == null)
                throw new InvalidOperationException(
                    "Adopter profile could not be found.");

            return historyRepository.GetAdoptionHistoryByAdopter(
                adopter.AdopterID);
        }

        public AdoptionHistory CompleteAdoption(
            AdoptionApplication application,
            string notes)
        {
            authorizationService.RequireAdmin();

            if (application == null)
                throw new ArgumentNullException(nameof(application));

            if (application.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            notes = string.IsNullOrWhiteSpace(notes) ? "" : notes.Trim();

            if (notes.Length > 1000)
                throw new ArgumentException(
                    "Adoption notes cannot exceed 1000 characters.");

            AdoptionHistory history = new AdoptionHistory
            {
                ApplicationID = application.ApplicationID,
                AdoptionDate = DateTime.Today,
                Notes = notes
            };

            using (SqlConnection connection = DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        string applicationQuery = @"
                            SELECT AnimalID
                            FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
                            WHERE ApplicationID = @ApplicationID
                            AND Status = 'Approved'";

                        int animalID;

                        using (SqlCommand command =
                            new SqlCommand(applicationQuery, connection, transaction))
                        {
                            command.Parameters.Add("@ApplicationID", SqlDbType.Int).Value =
                                application.ApplicationID;

                            object result = command.ExecuteScalar();

                            if (result == null || result == DBNull.Value)
                                throw new InvalidOperationException(
                                    "The application does not exist or is no longer approved.");

                            animalID = Convert.ToInt32(result);
                        }

                        bool animalUpdated =
                            animalRepository.MarkAnimalAsAdopted(
                                animalID, connection, transaction);

                        if (!animalUpdated)
                            throw new InvalidOperationException(
                                "The animal is no longer available or has already been adopted.");

                        int adoptionID = historyRepository.AddAdoptionHistory(
                            history, connection, transaction);

                        if (adoptionID <= 0)
                            throw new InvalidOperationException(
                                "Failed to save adoption history.");

                        transaction.Commit();

                        application.Status = ApplicationStatus.Approved;

                        return history;
                    }
                    catch
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                        }

                        throw;
                    }
                }
            }
        }
    }
}
