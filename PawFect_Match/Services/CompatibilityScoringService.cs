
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
            if (adopter == null)
                throw new ArgumentNullException(nameof(adopter));

            if (animal == null)
                throw new ArgumentNullException(nameof(animal));

            if (requirement == null)
                throw new ArgumentNullException(nameof(requirement));

            if (applicationID <= 0)
                throw new ArgumentException("Invalid application ID.");

            if (animal.AnimalID <= 0 ||
                requirement.AnimalID != animal.AnimalID)
            {
                throw new InvalidOperationException(
                    "Animal requirements do not match the selected animal.");
            }

            // Safety validation must happen before scoring.
            SafetyCheckResult safetyResult =
                _safetyCheckService.CheckAdopter(adopter, requirement);

            if (safetyResult == null ||
                !safetyResult.Passed ||
                safetyResult.NeedsReview)
            {
                throw new InvalidOperationException(
                    "Scoring cannot proceed because safety validation failed " +
                    "or administrator review is required.");
            }

            ValidateScoringInformation(adopter, animal);

            CompatibilityResult result = new CompatibilityResult
            {
                ApplicationID = applicationID,
                SafetyPassed = true,
                SafetyNotes = "All safety requirements passed."
            };

            decimal totalScore = 0;

            List<CompatibilityScoreDetail> details =
                new List<CompatibilityScoreDetail>();

            // 1. Animal Type - 20%
            decimal animalTypeFactor =
                GetPreferenceMatch(
                    adopter.PreferredAnimal,
                    animal.Species);

            AddScore(details, ref totalScore,
                "Animal Type", 20, animalTypeFactor);

            // 2. Animal Size - 15%
            decimal sizeFactor =
                GetRankedMatch(
                    adopter.PreferredSize,
                    animal.Size,
                    "Small", "Medium", "Large");

            AddScore(details, ref totalScore,
                "Animal Size", 15, sizeFactor);

            // 3. Living Arrangement - 20%
            decimal livingArrangementFactor =
                GetLivingArrangementMatch(adopter, animal);

            AddScore(details, ref totalScore,
                "Living Arrangement", 20, livingArrangementFactor);

            // 4. Yard / Space - 15%
            decimal yardFactor;

            if (requirement.RequiresFencedYard)
            {
                yardFactor = adopter.HasFencedYard ? 1.0m : 0.0m;
            }
            else
            {
                yardFactor = adopter.HasYard ? 1.0m : 0.5m;
            }

            AddScore(details, ref totalScore,
                "Yard / Space", 15, yardFactor);

            // 5. Activity Level - 20%
            decimal activityFactor =
                GetRankedMatch(
                    adopter.ActivityLevel,
                    animal.ActivityLevel,
                    "Low", "Moderate", "High");

            AddScore(details, ref totalScore,
                "Activity Level", 20, activityFactor);

            // 6. Other Pets - 10%
            decimal otherPetsFactor;

            if (!adopter.HasOtherPets)
            {
                otherPetsFactor = 1.0m;
            }
            else if (requirement.GoodWithOtherPets == true)
            {
                otherPetsFactor = 1.0m;
            }
            else
            {
                throw new InvalidOperationException(
                    "Other-pet compatibility must be verified before scoring.");
            }

            AddScore(details, ref totalScore,
                "Other Pets", 10, otherPetsFactor);

            // Store the completed scoring result.
            result.TotalScore = totalScore;
            result.Details = details;

            // Save the result and its six scoring details.
            _compatibilityRepository.SaveCompatibilityResult(result);

            return result;
        }

        // Validate information required for compatibility scoring.
        private void ValidateScoringInformation(
            Adopter adopter,
            Animal animal)
        {
            if (string.IsNullOrWhiteSpace(adopter.PreferredAnimal))
                throw new InvalidOperationException(
                    "Adopter animal preference requires verification.");

            if (string.IsNullOrWhiteSpace(adopter.PreferredSize))
                throw new InvalidOperationException(
                    "Adopter size preference requires verification.");

            if (string.IsNullOrWhiteSpace(adopter.HomeType))
                throw new InvalidOperationException(
                    "Adopter home type requires verification.");

            if (string.IsNullOrWhiteSpace(adopter.ActivityLevel))
                throw new InvalidOperationException(
                    "Adopter activity level requires verification.");

            if (string.IsNullOrWhiteSpace(animal.Species))
                throw new InvalidOperationException(
                    "Animal species requires verification.");

            if (string.IsNullOrWhiteSpace(animal.Size))
                throw new InvalidOperationException(
                    "Animal size requires verification.");

            if (string.IsNullOrWhiteSpace(animal.ActivityLevel))
                throw new InvalidOperationException(
                    "Animal activity level requires verification.");

            ValidateAdopterPreference(
                adopter.PreferredAnimal, "Dog", "Cat");

            ValidateAdopterPreference(
                adopter.PreferredSize,
                "Small", "Medium", "Large");

            ValidateAdopterPreference(
                adopter.ActivityLevel,
                "Low", "Moderate", "High");

            ValidateAnimalValue(animal.Species, "Dog", "Cat");

            ValidateAnimalValue(
                animal.Size, "Small", "Medium", "Large");

            ValidateAnimalValue(
                animal.ActivityLevel, "Low", "Moderate", "High");
        }

        // Validate adopter preferences, including No preference.
        private void ValidateAdopterPreference(
            string value,
            params string[] allowedValues)
        {
            if (value.Trim().Equals(
                "No preference",
                StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            ValidateAnimalValue(value, allowedValues);
        }

        // Validate an actual animal or supported preference value.
        private void ValidateAnimalValue(
            string value,
            params string[] allowedValues)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException(
                    "A required compatibility value is missing.");

            foreach (string allowedValue in allowedValues)
            {
                if (value.Trim().Equals(
                    allowedValue,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            throw new InvalidOperationException(
                "The value '" + value +
                "' is not recognized and requires verification.");
        }

        // Compare adopter preference with animal information.
        private decimal GetPreferenceMatch(
            string adopterPreference,
            string animalValue)
        {
            if (adopterPreference.Trim().Equals(
                "No preference",
                StringComparison.OrdinalIgnoreCase))
            {
                return 1.0m;
            }

            return adopterPreference.Trim().Equals(
                animalValue.Trim(),
                StringComparison.OrdinalIgnoreCase)
                ? 1.0m
                : 0.0m;
        }

        // Compare values using the existing ranking system.
        private decimal GetRankedMatch(
            string adopterValue,
            string animalValue,
            string first,
            string second,
            string third)
        {
            if (adopterValue.Trim().Equals(
                "No preference",
                StringComparison.OrdinalIgnoreCase))
            {
                return 1.0m;
            }

            if (adopterValue.Trim().Equals(
                animalValue.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                return 1.0m;
            }

            int adopterRank =
                GetRank(adopterValue, first, second, third);

            int animalRank =
                GetRank(animalValue, first, second, third);

            if (adopterRank == 0 || animalRank == 0)
            {
                throw new InvalidOperationException(
                    "Ranking information requires verification.");
            }

            // Adjacent levels receive a partial match.
            if (Math.Abs(adopterRank - animalRank) == 1)
                return 0.5m;

            return 0.0m;
        }

        // Convert a ranked value into its numerical position.
        private int GetRank(
            string value,
            string first,
            string second,
            string third)
        {
            if (value.Trim().Equals(
                first, StringComparison.OrdinalIgnoreCase))
                return 1;

            if (value.Trim().Equals(
                second, StringComparison.OrdinalIgnoreCase))
                return 2;

            if (value.Trim().Equals(
                third, StringComparison.OrdinalIgnoreCase))
                return 3;

            return 0;
        }

        // Evaluate the adopter's living arrangement.
        private decimal GetLivingArrangementMatch(
            Adopter adopter,
            Animal animal)
        {
            string homeType = adopter.HomeType.Trim();

            if (homeType.Equals(
                "House", StringComparison.OrdinalIgnoreCase))
            {
                return 1.0m;
            }

            if (homeType.Equals(
                "Apartment", StringComparison.OrdinalIgnoreCase))
            {
                if (animal.Species.Equals(
                    "Cat", StringComparison.OrdinalIgnoreCase))
                {
                    return 1.0m;
                }

                if (animal.Species.Equals(
                    "Dog", StringComparison.OrdinalIgnoreCase))
                {
                    if (animal.Size.Equals(
                        "Small", StringComparison.OrdinalIgnoreCase))
                        return 1.0m;

                    if (animal.Size.Equals(
                        "Medium", StringComparison.OrdinalIgnoreCase))
                        return 0.5m;

                    if (animal.Size.Equals(
                        "Large", StringComparison.OrdinalIgnoreCase))
                        return 0.0m;
                }
            }

            throw new InvalidOperationException(
                "The living arrangement requires administrator verification.");
        }

        // Calculate and store one scoring criterion.
        private void AddScore(
            List<CompatibilityScoreDetail> details,
            ref decimal totalScore,
            string criterion,
            decimal weight,
            decimal matchFactor)
        {
            if (matchFactor < 0.0m || matchFactor > 1.0m)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(matchFactor),
                    "Match factor must be between 0 and 1.");
            }

            CompatibilityScoreDetail detail =
                new CompatibilityScoreDetail
                {
                    CriterionName = criterion,
                    Weight = weight,
                    MatchFactor = matchFactor,
                    EarnedPoints = weight * matchFactor
                };

            details.Add(detail);
            totalScore += detail.EarnedPoints;
        }
    }
}
