
using System;
using System.Data.SqlClient;
using PawFect_Match.Data;
using PawFect_Match.Helpers;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class AdoptionService
    {
        private readonly AuthorizationService _authorizationService;
        private readonly AnimalRepository _animalRepository;
        private readonly ApplicationRepository _applicationRepository;
        private readonly AdoptionHistoryRepository _historyRepository;

        public AdoptionService()
        {
            _authorizationService = new AuthorizationService();
            _animalRepository = new AnimalRepository();
            _applicationRepository = new ApplicationRepository();
            _historyRepository = new AdoptionHistoryRepository();
        }

        // Complete an approved adoption
        public AdoptionHistory CompleteAdoption(
            AdoptionApplication application,
            string notes)
        {
            // Only administrators can complete adoptions.
            _authorizationService.RequireAdmin();

            if (application == null)
            {
                throw new ArgumentNullException(nameof(application));
            }

            if (application.ApplicationID <= 0 ||
                application.AnimalID <= 0)
            {
                throw new ArgumentException(
                    "Invalid application or animal information.");
            }

            if (application.Status != ApplicationStatus.Approved)
            {
                throw new InvalidOperationException(
                    "Only approved applications can be completed.");
            }

            AdoptionHistory history = new AdoptionHistory
            {
                ApplicationID = application.ApplicationID,
                AdoptionDate = DateTime.Now,
                Notes = notes ?? ""
            };

            using (SqlConnection connection =
                DatabaseConnection.GetConnection())
            {
                connection.Open();

                using (SqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // Verify the application is still approved.
                        bool isApproved =
                            _applicationRepository.IsApplicationApproved(
                                application.ApplicationID,
                                connection,
                                transaction);

                        if (!isApproved)
                        {
                            throw new InvalidOperationException(
                                "The application is no longer approved.");
                        }

                        // Mark the animal as adopted.
                        bool animalUpdated =
                            _animalRepository.MarkAnimalAsAdopted(
                                application.AnimalID,
                                connection,
                                transaction);

                        if (!animalUpdated)
                        {
                            throw new InvalidOperationException(
                                "The animal is no longer available for adoption.");
                        }

                        // Save the adoption history.
                        int adoptionID =
                            _historyRepository.AddAdoptionHistory(
                                history,
                                connection,
                                transaction);

                        if (adoptionID <= 0)
                        {
                            throw new InvalidOperationException(
                                "Failed to save adoption history.");
                        }

                        // Commit all database changes.
                        transaction.Commit();

                        application.Status = ApplicationStatus.Approved;

                        return history;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
