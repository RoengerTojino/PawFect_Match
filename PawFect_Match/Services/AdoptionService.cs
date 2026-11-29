
using System;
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
        private readonly AuthorizationService _authorizationService;
        private readonly AnimalRepository _animalRepository;
        private readonly AdoptionHistoryRepository _historyRepository;

        public AdoptionService()
        {
            _authorizationService = new AuthorizationService();
            _animalRepository = new AnimalRepository();
            _historyRepository = new AdoptionHistoryRepository();
        }

        // Complete an approved adoption.
        public AdoptionHistory CompleteAdoption(
            AdoptionApplication application,
            string notes)
        {
            _authorizationService.RequireAdmin();

            if (application == null)
                throw new ArgumentNullException(nameof(application));

            if (application.ApplicationID <= 0)
            {
                throw new ArgumentException(
                    "Invalid application ID.");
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
                    connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        // Retrieve the real animal ID from the approved
                        // application while locking the application row.
                        string applicationQuery = @"
                            SELECT AnimalID
                            FROM tbl_Applications WITH (UPDLOCK, HOLDLOCK)
                            WHERE ApplicationID = @ApplicationID
                            AND Status = 'Approved'";

                        int animalID;

                        using (SqlCommand command =
                            new SqlCommand(
                                applicationQuery,
                                connection,
                                transaction))
                        {
                            command.Parameters.Add(
                                "@ApplicationID", SqlDbType.Int).Value =
                                application.ApplicationID;

                            object databaseAnimalID =
                                command.ExecuteScalar();

                            if (databaseAnimalID == null ||
                                databaseAnimalID == DBNull.Value)
                            {
                                throw new InvalidOperationException(
                                    "The application does not exist or is no longer approved.");
                            }

                            animalID = Convert.ToInt32(databaseAnimalID);
                        }

                        // Mark the actual animal linked to the approved
                        // application as adopted.
                        bool animalUpdated =
                            _animalRepository.MarkAnimalAsAdopted(
                                animalID,
                                connection,
                                transaction);

                        if (!animalUpdated)
                        {
                            throw new InvalidOperationException(
                                "The animal is no longer available for adoption " +
                                "or has already been adopted.");
                        }

                        // Insert the adoption history in the same transaction.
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

                        history.AdoptionID = adoptionID;

                        // Commit all changes together.
                        transaction.Commit();

                        // The application remains Approved.
                        // The animal's status and adoption history
                        // indicate that the adoption was completed.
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
