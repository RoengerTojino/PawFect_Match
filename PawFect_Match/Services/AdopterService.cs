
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

        // Retrieve the currently logged-in adopter's profile
        public Adopter GetMyProfile()
        {
            _authorizationService.RequireAdopter();

            int userID = SessionContext.CurrentUser.UserID;

            return _adopterRepository.GetAdopterByUserID(userID);
        }

        // Update the currently logged-in adopter's profile
        public bool UpdateMyProfile(Adopter adopter)
        {
            _authorizationService.RequireAdopter();

            if (adopter == null)
                throw new ArgumentNullException(nameof(adopter));

            int userID = SessionContext.CurrentUser.UserID;

            // Always use the logged-in user's ID
            // instead of trusting an ID supplied by the form.
            Adopter existing =
                _adopterRepository.GetAdopterByUserID(userID);

            if (existing == null)
                throw new InvalidOperationException(
                    "Adopter profile was not found.");

            if (string.IsNullOrWhiteSpace(adopter.FullName))
                throw new ArgumentException("Full name is required.");

            if (string.IsNullOrWhiteSpace(adopter.HomeType))
                throw new ArgumentException("Home type is required.");

            if (string.IsNullOrWhiteSpace(adopter.ActivityLevel))
                throw new ArgumentException("Activity level is required.");

            if (string.IsNullOrWhiteSpace(adopter.ExperienceLevel))
                throw new ArgumentException("Experience level is required.");

            // Preserve database identity
            adopter.AdopterID = existing.AdopterID;
            adopter.UserID = userID;

            adopter.FullName = adopter.FullName.Trim();

            bool updated =
                _adopterRepository.UpdateAdopterProfile(adopter);

            if (!updated)
                throw new InvalidOperationException(
                    "Failed to update adopter profile.");

            return true;
        }
    }
}
