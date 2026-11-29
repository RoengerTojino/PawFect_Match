
using System;
using System.Collections.Generic;
using PawFect_Match.Models;
using PawFect_Match.Repositories;

namespace PawFect_Match.Services
{
    public class CompatibilityScoringService
    {
        private readonly SafetyCheckService _safetyCheckService;
        private readonly CompatibilityRepository _compatibilityRepository;

        public CompatibilityScoringService()
        {
            _safetyCheckService = new SafetyCheckService();
            _compatibilityRepository = new CompatibilityRepository();
        }

        public CompatibilityResult CalculateScore(
            Adopter adopter,
            Animal animal,
            AnimalRequirement requirement,
            int applicationID)
        {
            // Validate required information
            if (adopter == null || animal == null || requirement == null)
            {
                throw new ArgumentNullException(
                    "Adopter, animal, and requirements are required.");
            }

            if (applicationID <= 0)
            {
                throw new ArgumentException("Invalid application ID.");
            }

            // SAFETY VALIDATION FIRST
            SafetyCheckResult safetyResult =
                _safetyCheckService.CheckAdopter(adopter, requirement);

            if (!safetyResult.Passed)
            {
                throw new InvalidOperationException(
                    "Compatibility scoring cannot proceed. " +
                    "Safety validation failed or requires administrator review.");
            }

            CompatibilityResult result = new CompatibilityResult();

            result.ApplicationID = applicationID;

            decimal totalScore = 0;

            List<CompatibilityScoreDetail> details =
                new List<CompatibilityScoreDetail>();

            // 1. Animal Type - 20%
            AddScore(details, ref totalScore,
                "Animal Type", 20,
                adopter.PreferredAnimal, animal.Species);

            // 2. Animal Size - 15%
            AddScore(details, ref totalScore,
                "Animal Size", 15,
                adopter.PreferredSize, animal.Size);

            // 3. Living Arrangement - 20%
            AddScore(details, ref totalScore,
                "Living Arrangement", 20,
                "Any", "Any");

            // 4. Yard Availability - 15%
            string yardRequirement = "Any";

            if (animal.Species == "Dog" &&
                animal.Size == "Large")
            {
                yardRequirement = "Yard";
            }

            string adopterYard =
                adopter.HasYard ? "Yard" : "No Yard";

            AddScore(details, ref totalScore,
                "Yard Availability", 15,
                adopterYard, yardRequirement);

            // 5. Activity Level - 20%
            AddScore(details, ref totalScore,
                "Activity Level", 20,
                adopter.ActivityLevel, animal.ActivityLevel);

            // 6. Other Pets - 10%
            AddScore(details, ref totalScore,
                "Other Pets", 10,
                "Any", "Any");

            // Prepare the result
            result.TotalScore = totalScore;
            result.Details = details;
            result.SafetyPassed = true;
            result.SafetyNotes = "All safety requirements passed.";

            // Save the overall score and scoring details
            _compatibilityRepository.SaveCompatibilityResult(result);

            return result;
        }

        private void AddScore(
            List<CompatibilityScoreDetail> details,
            ref decimal totalScore,
            string criterion,
            decimal weight,
            string adopterValue,
            string animalValue)
        {
            decimal matchFactor = 0;

            if (string.Equals(adopterValue, "Any",
                StringComparison.OrdinalIgnoreCase) ||
                string.Equals(animalValue, "Any",
                StringComparison.OrdinalIgnoreCase))
            {
                matchFactor = 1;
            }
            else if (!string.IsNullOrWhiteSpace(adopterValue) &&
                     !string.IsNullOrWhiteSpace(animalValue))
            {
                matchFactor = string.Equals(
                    adopterValue.Trim(),
                    animalValue.Trim(),
                    StringComparison.OrdinalIgnoreCase)
                    ? 1 : 0;
            }

            decimal earnedPoints = weight * matchFactor;

            CompatibilityScoreDetail detail =
                new CompatibilityScoreDetail();

            detail.CriterionName = criterion;
            detail.Weight = weight;
            detail.MatchFactor = matchFactor;
            detail.EarnedPoints = earnedPoints;

            details.Add(detail);

            totalScore += earnedPoints;
        }
    }
}
