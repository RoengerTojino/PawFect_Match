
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
        private readonly ApplicationRepository _applicationRepository;
        private readonly CompatibilityRepository _compatibilityRepository;
        private readonly CompatibilityScoringService _compatibilityScoringService;

        public ApplicationService()
        {
            _safetyCheckService = new SafetyCheckService();
            _authorizationService = new AuthorizationService();
            _adopterRepository = new AdopterRepository();
            _applicationRepository = new ApplicationRepository();
            _compatibilityRepository = new CompatibilityRepository();
            _compatibilityScoringService = new CompatibilityScoringService();
        }

        // Create and save a new adoption application
        public AdoptionApplication CreateApplication(
            Adopter adopter,
            Animal animal,
            AnimalRequirement requirement,
            string adopterMessage)
        {
            _authorizationService.RequireAdopter();

            if (adopter == null || animal == null || requirement == null)
                throw new ArgumentException("Required information is missing.");

            if (SessionContext.CurrentUser.UserID != adopter.UserID)
            {
                throw new UnauthorizedAccessException(
                    "You cannot submit an application using another adopter's account.");
            }

            if (animal.IsArchived || animal.Status != "Available")
            {
                throw new InvalidOperationException(
                    "This animal is not available for adoption.");
            }

            SafetyCheckResult safetyResult =
                _safetyCheckService.CheckAdopter(adopter, requirement);

            if (!safetyResult.Passed)
            {
                throw new InvalidOperationException(
                    "Safety check failed or requires review.");
            }

            AdoptionApplication application = new AdoptionApplication
            {
                AnimalID = animal.AnimalID,
                AdopterID = adopter.AdopterID,
                SubmittedAt = DateTime.Now,
                Status = ApplicationStatus.Submitted,
                AdopterMessage = adopterMessage ?? ""
            };

            int applicationID =
    _applicationRepository.AddApplication(application);

            if (applicationID <= 0)
            {
                throw new InvalidOperationException(
                    "Failed to save the adoption application.");
            }

            // Automatically calculate and save the compatibility score
            CompatibilityResult compatibilityResult =
                _compatibilityScoringService.CalculateScore(
                    adopter,
                    animal,
                    requirement,
                    applicationID);

            if (compatibilityResult == null)
            {
                throw new InvalidOperationException(
                    "Failed to calculate the compatibility score.");
            }

            return application;
        }

        // Withdraw an adopter's own application
        public void WithdrawApplication(AdoptionApplication application)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _authorizationService.RequireAdopter();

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

            bool updated =
                _applicationRepository.UpdateApplicationStatus(
                    application.ApplicationID,
                    ApplicationStatus.Withdrawn);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Failed to update the application in the database.");
            }

            application.Status = ApplicationStatus.Withdrawn;
        }

        // Approve or reject an application as an administrator
        public void ReviewApplication(
            AdoptionApplication application,
            int adminUserID,
            bool approve,
            string reviewNotes)
        {
            if (application == null)
                throw new ArgumentNullException(nameof(application));

            _authorizationService.RequireAdmin();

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

            ApplicationStatus newStatus = approve
                ? ApplicationStatus.Approved
                : ApplicationStatus.Rejected;

            bool updated = _applicationRepository.ReviewApplication(
                application.ApplicationID,
                adminUserID,
                newStatus,
                reviewNotes);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Failed to save the application review. It may have already been reviewed.");
            }

            application.ReviewedBy = adminUserID;
            application.ReviewedAt = DateTime.Now;
            application.ReviewNotes = reviewNotes ?? "";
            application.Status = newStatus;
        }


        // Retrieve compatibility result for an application
        public CompatibilityResult GetCompatibilityResult(int applicationID)
        {
            _authorizationService.RequireLogin();

            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            // Retrieve the application belonging to the logged-in adopter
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
                    application => application.ApplicationID == applicationID);

                if (!ownsApplication)
                    throw new UnauthorizedAccessException(
                        "You cannot access another adopter's application.");
            }
            else if (SessionContext.CurrentUser.Role != UserRole.Admin)
            {
                throw new UnauthorizedAccessException(
                    "You are not authorized to view compatibility results.");
            }

            CompatibilityResult result =
                _compatibilityRepository.GetResultByApplicationID(applicationID);

            if (result == null)
                throw new InvalidOperationException(
                    "No compatibility result was found for this application.");

            return result;
        }

        // Retrieve all applications for administrator review
        public List<AdoptionApplication> GetAllApplications()
        {
            // Only administrators can view all applications
            _authorizationService.RequireAdmin();

            return _applicationRepository.GetAllApplications();
        }
    }
}
