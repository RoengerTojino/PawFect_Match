
using System;
using PawFect_Match.Models;
using PawFect_Match.Repositories;
using PawFect_Match.Helpers;

namespace PawFect_Match.Services
{
    public class AdopterService
    {
        private readonly AdopterRepository _adopterRepository;
        private readonly AuthorizationService _authorizationService;

        public AdopterService()
        {
            _adopterRepository = new AdopterRepository();
            _authorizationService = new AuthorizationService();
        }

        // Retrieve the currently logged-in adopter's profile.
        public Adopter GetMyProfile()
        {
            _authorizationService.RequireAdopter();

            int userID = SessionContext.CurrentUser.UserID;

            Adopter adopter =
                _adopterRepository.GetAdopterByUserID(userID);

            if (adopter == null)
            {
                throw new InvalidOperationException(
                    "Adopter profile was not found.");
            }

            return adopter;
        }

        // Update the currently logged-in adopter's profile.
        public bool UpdateMyProfile(Adopter adopter)
        {
            _authorizationService.RequireAdopter();

            if (adopter == null)
                throw new ArgumentNullException(nameof(adopter));

            int userID = SessionContext.CurrentUser.UserID;

            Adopter existing =
                _adopterRepository.GetAdopterByUserID(userID);

            if (existing == null)
            {
                throw new InvalidOperationException(
                    "Adopter profile was not found.");
            }

            ValidateAdopter(adopter);

            // Preserve database identity and account information.
            adopter.AdopterID = existing.AdopterID;
            adopter.UserID = userID;
            adopter.Username = existing.Username;
            adopter.Email = existing.Email;
            adopter.PasswordHash = existing.PasswordHash;
            adopter.IsActive = existing.IsActive;
            adopter.CreatedAt = existing.CreatedAt;

            adopter.FullName = adopter.FullName.Trim();
            adopter.Phone = NormalizeOptional(adopter.Phone);
            adopter.Address = NormalizeOptional(adopter.Address);

            adopter.PreferredAnimal =
                NormalizePreference(adopter.PreferredAnimal);

            adopter.PreferredSize =
                NormalizePreference(adopter.PreferredSize);

            adopter.HomeType = adopter.HomeType.Trim();
            adopter.ActivityLevel = adopter.ActivityLevel.Trim();

            adopter.OtherPetDetails =
                NormalizeOptional(adopter.OtherPetDetails);

            adopter.ChildrenAgeGroup =
                NormalizeOptional(adopter.ChildrenAgeGroup);

            adopter.ExperienceLevel =
                adopter.ExperienceLevel.Trim();

            bool updated =
                _adopterRepository.UpdateAdopterProfile(adopter);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Failed to update adopter profile.");
            }

            return true;
        }

        // Validate adopter information against database column limits.
        private void ValidateAdopter(Adopter adopter)
        {
            ValidateRequired(adopter.FullName, 120, "Full name");
            ValidateOptional(adopter.Phone, 30, "Phone");
            ValidateOptional(adopter.Address, 300, "Address");

            ValidateRequired(adopter.HomeType, 30, "Home type");
            ValidateRequired(adopter.ActivityLevel, 20, "Activity level");

            ValidateOptional(
                adopter.OtherPetDetails, 500, "Other pet details");

            ValidateOptional(
                adopter.ChildrenAgeGroup, 50, "Children age group");

            ValidateRequired(
                adopter.ExperienceLevel, 30, "Experience level");

            // Preferences may be blank because they will become
            // "No preference" before being saved.
            ValidatePreference(adopter.PreferredAnimal, 20, "Preferred animal");
            ValidatePreference(adopter.PreferredSize, 20, "Preferred size");

            if (adopter.HasFencedYard && !adopter.HasYard)
            {
                throw new ArgumentException(
                    "A fenced yard requires the adopter to have a yard.");
            }

            if (!adopter.HasOtherPets &&
                !string.IsNullOrWhiteSpace(adopter.OtherPetDetails))
            {
                throw new ArgumentException(
                    "Other pet details should only be provided when the adopter has other pets.");
            }

            if (!adopter.HasChildren &&
                !string.IsNullOrWhiteSpace(adopter.ChildrenAgeGroup))
            {
                throw new ArgumentException(
                    "Children age information should only be provided when the adopter has children.");
            }
        }

        private void ValidateRequired(
            string value,
            int maximumLength,
            string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    fieldName + " is required.");
            }

            if (value.Trim().Length > maximumLength)
            {
                throw new ArgumentException(
                    fieldName + " cannot exceed " +
                    maximumLength + " characters.");
            }
        }

        private void ValidateOptional(
            string value,
            int maximumLength,
            string fieldName)
        {
            if (value != null && value.Trim().Length > maximumLength)
            {
                throw new ArgumentException(
                    fieldName + " cannot exceed " +
                    maximumLength + " characters.");
            }
        }

        private void ValidatePreference(
            string value,
            int maximumLength,
            string fieldName)
        {
            if (value != null && value.Trim().Length > maximumLength)
            {
                throw new ArgumentException(
                    fieldName + " cannot exceed " +
                    maximumLength + " characters.");
            }
        }

        private string NormalizeOptional(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim();
        }

        private string NormalizePreference(string value)
        {
            return string.IsNullOrWhiteSpace(value)
                ? "No preference"
                : value.Trim();
        }
    }
}
