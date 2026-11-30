
using System;
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Helpers;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class ApplicationService
    {
        private readonly SafetyCheckService _safetyCheckService;
        private readonly AuthorizationService _authorizationService;
        private readonly AdopterRepository _adopterRepository;
        private readonly AnimalRepository _animalRepository;
        private readonly AnimalRequirementRepository _requirementRepository;
        private readonly ApplicationRepository _applicationRepository;
        private readonly CompatibilityRepository _compatibilityRepository;
        private readonly CompatibilityScoringService _compatibilityScoringService;

        public ApplicationService()
        {
            _safetyCheckService = new SafetyCheckService();
            _authorizationService = new AuthorizationService();

            _adopterRepository = new AdopterRepository();
            _animalRepository = new AnimalRepository();
            _requirementRepository = new AnimalRequirementRepository();

            _applicationRepository = new ApplicationRepository();
            _compatibilityRepository = new CompatibilityRepository();
            _compatibilityScoringService = new CompatibilityScoringService();
        }

        // Create and save a new adoption application.
        public AdoptionApplication CreateApplication(
            Adopter adopter,
            Animal animal,
            AnimalRequirement requirement,
            string adopterMessage)
        {
            _authorizationService.RequireAdopter();

            if (adopter == null || animal == null || requirement == null)
                throw new ArgumentException(
                    "Required information is missing.");

            if (animal.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (adopterMessage != null && adopterMessage.Length > 1000)
                throw new ArgumentException(
                    "Adopter message cannot exceed 1000 characters.");

            // Retrieve the authenticated adopter's actual profile.
            Adopter currentAdopter =
                _adopterRepository.GetAdopterByUserID(
                    SessionContext.CurrentUser.UserID);

            if (currentAdopter == null)
                throw new InvalidOperationException(
                    "Adopter profile could not be found.");

            if (currentAdopter.AdopterID != adopter.AdopterID)
            {
                throw new UnauthorizedAccessException(
                    "You cannot submit an application using another adopter's profile.");
            }

            // Never trust animal information supplied by the caller.
            Animal currentAnimal =
                _animalRepository.GetAnimalByID(animal.AnimalID);

            if (currentAnimal == null ||
                currentAnimal.IsArchived ||
                !string.Equals(
                    currentAnimal.Status,
                    "Available",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "This animal is not available for adoption.");
            }

            // Retrieve the actual safety requirements from the database.
            AnimalRequirement currentRequirement =
                _requirementRepository.GetRequirementsByAnimalID(
                    currentAnimal.AnimalID);

            if (currentRequirement == null)
            {
                throw new InvalidOperationException(
                    "Animal safety requirements have not been registered. " +
                    "Administrator review is required.");
            }

            // Safety validation must pass before application creation.
            SafetyCheckResult safetyResult =
                _safetyCheckService.CheckAdopter(
                    currentAdopter,
                    currentRequirement);

            if (!safetyResult.Passed || safetyResult.NeedsReview)
            {
                throw new InvalidOperationException(
                    "The application cannot proceed because safety validation " +
                    "failed or administrator review is required.");
            }

            AdoptionApplication application =
                new AdoptionApplication
                {
                    AnimalID = currentAnimal.AnimalID,
                    AdopterID = currentAdopter.AdopterID,
                    SubmittedAt = DateTime.Now,
                    Status = ApplicationStatus.Submitted,
                    AdopterMessage = string.IsNullOrWhiteSpace(adopterMessage)
                        ? ""
                        : adopterMessage.Trim()
                };

            int applicationID =
                _applicationRepository.AddApplication(application);

            if (applicationID <= 0)
            {
                throw new InvalidOperationException(
                    "Failed to save the adoption application.");
            }

            try
            {
                // Calculate using database-backed adopter, animal,
                // and requirement information.
                CompatibilityResult compatibilityResult =
                    _compatibilityScoringService.CalculateScore(
                        currentAdopter,
                        currentAnimal,
                        currentRequirement,
                        applicationID);

                if (compatibilityResult == null)
                {
                    throw new InvalidOperationException(
                        "Failed to calculate the compatibility score.");
                }

                return application;
            }
            catch
            {
                // Remove the application only if its score was not saved.
                try
                {
                    _applicationRepository.DeleteApplicationIfUnscored(
                        applicationID);
                }
                catch
                {
                    // Preserve the original scoring or database exception.
                }

                throw;
            }
        }

        // Withdraw an adopter's own application.
        public void WithdrawApplication(AdoptionApplication application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _authorizationService.RequireAdopter();

            if (application.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            Adopter currentAdopter =
                _adopterRepository.GetAdopterByUserID(
                    SessionContext.CurrentUser.UserID);

            if (currentAdopter == null)
            {
                throw new InvalidOperationException(
                    "Adopter profile could not be found.");
            }

            if (currentAdopter.AdopterID != application.AdopterID)
            {
                throw new UnauthorizedAccessException(
                    "You cannot withdraw another adopter's application.");
            }

            if (application.Status != ApplicationStatus.Submitted &&
                application.Status != ApplicationStatus.UnderReview)
            {
                throw new InvalidOperationException(
                    "This application cannot be withdrawn.");
            }

            // Ownership is also checked inside the SQL UPDATE.
            bool updated =
                _applicationRepository.WithdrawApplication(
                    application.ApplicationID,
                    currentAdopter.AdopterID);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "The application could not be withdrawn. " +
                    "It may have already been reviewed or withdrawn.");
            }

            application.Status = ApplicationStatus.Withdrawn;
        }

        // Approve or reject an application as an administrator.
        public void ReviewApplication(
            AdoptionApplication application,
            int adminUserID,
            bool approve,
            string reviewNotes)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _authorizationService.RequireAdmin();

            if (application.ApplicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (SessionContext.CurrentUser.UserID != adminUserID)
            {
                throw new UnauthorizedAccessException(
                    "You cannot review applications using another administrator's account.");
            }

            if (application.Status != ApplicationStatus.Submitted &&
                application.Status != ApplicationStatus.UnderReview)
            {
                throw new InvalidOperationException(
                    "This application cannot be reviewed.");
            }

            if (string.IsNullOrWhiteSpace(reviewNotes))
            {
                throw new ArgumentException(
                    "A review note or decision reason is required.");
            }

            reviewNotes = reviewNotes.Trim();

            if (reviewNotes.Length > 1000)
                throw new ArgumentException(
                    "Review notes cannot exceed 1000 characters.");

            ApplicationStatus newStatus = approve
                ? ApplicationStatus.Approved
                : ApplicationStatus.Rejected;

            bool updated =
                _applicationRepository.ReviewApplication(
                    application.ApplicationID,
                    adminUserID,
                    newStatus,
                    reviewNotes);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Failed to save the application review. " +
                    "It may have already been reviewed.");
            }

            application.ReviewedBy = adminUserID;
            application.ReviewedAt = DateTime.Now;
            application.ReviewNotes = reviewNotes;
            application.Status = newStatus;
        }

        // Retrieve compatibility result for an application.
        public CompatibilityResult GetCompatibilityResult(int applicationID)
        {
            _authorizationService.RequireLogin();

            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (SessionContext.CurrentUser.Role == UserRole.Adopter)
            {
                Adopter adopter =
                    _adopterRepository.GetAdopterByUserID(
                        SessionContext.CurrentUser.UserID);

                if (adopter == null)
                    throw new InvalidOperationException(
                        "Adopter profile was not found.");

                List<AdoptionApplication> applications =
                    _applicationRepository.GetApplicationsByAdopter(
                        adopter.AdopterID);

                bool ownsApplication = applications.Exists(
                    application =>
                        application.ApplicationID == applicationID);

                if (!ownsApplication)
                {
                    throw new UnauthorizedAccessException(
                        "You cannot access another adopter's application.");
                }
            }
            else if (SessionContext.CurrentUser.Role != UserRole.Admin)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view compatibility results.");
            }

            CompatibilityResult result =
                _compatibilityRepository.GetResultByApplicationID(
                    applicationID);

            if (result == null)
            {
                throw new InvalidOperationException(
                    "No compatibility result was found for this application.");
            }

            return result;
        }

        // Retrieve all applications for administrator review.
        public List<AdoptionApplication> GetAllApplications()
        {
            _authorizationService.RequireAdmin();

            return _applicationRepository.GetAllApplications();
        }
    }
}
