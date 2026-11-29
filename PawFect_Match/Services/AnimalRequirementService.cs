
using System;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class AnimalRequirementService
    {
        private readonly AnimalRequirementRepository
            _requirementRepository;

        private readonly AuthorizationService
            _authorizationService;

        public AnimalRequirementService()
        {
            _requirementRepository =
                new AnimalRequirementRepository();

            _authorizationService =
                new AuthorizationService();
        }

        // Register requirements for an animal
        public void AddRequirements(
            AnimalRequirement requirement)
        {
            _authorizationService.RequireAdmin();

            ValidateRequirement(requirement);

            // New requirements must be verified explicitly.
            // Do not automatically mark them as verified.
            _requirementRepository.AddRequirements(requirement);
        }

        // Retrieve requirements for a specific animal
        public AnimalRequirement GetRequirements(int animalID)
        {
            _authorizationService.RequireLogin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            return _requirementRepository
                .GetRequirementsByAnimalID(animalID);
        }

        // Update existing animal requirements
        public void UpdateRequirements(
            AnimalRequirement requirement)
        {
            _authorizationService.RequireAdmin();

            ValidateRequirement(requirement);

            bool updated =
                _requirementRepository.UpdateRequirements(
                    requirement);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "No existing requirements were found to update.");
            }
        }

        // Verify requirements after an admin checks the information
        public void VerifyRequirements(int animalID)
        {
            _authorizationService.RequireAdmin();

            if (animalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            AnimalRequirement requirement =
                _requirementRepository
                    .GetRequirementsByAnimalID(animalID);

            if (requirement == null)
            {
                throw new InvalidOperationException(
                    "Cannot verify requirements because none exist.");
            }

            requirement.RequirementsVerified = true;

            bool updated =
                _requirementRepository.UpdateRequirements(
                    requirement);

            if (!updated)
            {
                throw new InvalidOperationException(
                    "Requirements could not be verified.");
            }
        }

        // Validate requirement information
        private void ValidateRequirement(
            AnimalRequirement requirement)
        {
            if (requirement == null)
                throw new ArgumentNullException(nameof(requirement));

            if (requirement.AnimalID <= 0)
                throw new ArgumentException("Invalid animal ID.");

            if (string.IsNullOrWhiteSpace(
                requirement.MinimumExperience))
            {
                throw new ArgumentException(
                    "Minimum experience is required.");
            }

            string experience =
                requirement.MinimumExperience.Trim();

            if (!experience.Equals(
                    "Beginner",
                    StringComparison.OrdinalIgnoreCase) &&
                !experience.Equals(
                    "Intermediate",
                    StringComparison.OrdinalIgnoreCase) &&
                !experience.Equals(
                    "Experienced",
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Minimum experience must be Beginner, Intermediate, or Experienced.");
            }

            requirement.MinimumExperience = experience;

            requirement.RequirementNotes =
                requirement.RequirementNotes == null
                ? ""
                : requirement.RequirementNotes.Trim();
        }
    }
}
