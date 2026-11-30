
using System;
using PawFect_Match.Models;

namespace PawFect_Match.Services
{
    public class SafetyCheckService
    {
        public SafetyCheckResult CheckAdopter(
            Adopter adopter,
            AnimalRequirement requirement)
        {
            SafetyCheckResult result = new SafetyCheckResult();

            if (adopter == null || requirement == null)
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Adopter information or animal requirements are missing.");

                return result;
            }

            if (!requirement.RequirementsVerified)
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Animal requirements have not been verified.");
            }

            // Check fenced yard requirement.
            if (requirement.RequiresFencedYard &&
                !adopter.HasFencedYard)
            {
                result.Passed = false;
                result.Issues.Add(
                    "This animal requires a fenced yard.");
            }

            // Check compatibility with children.
            if (adopter.HasChildren)
            {
                if (requirement.GoodWithChildren == null)
                {
                    result.NeedsReview = true;
                    result.Issues.Add(
                        "Compatibility with children is unknown.");
                }
                else if (requirement.GoodWithChildren == false)
                {
                    result.Passed = false;
                    result.Issues.Add(
                        "This animal is not suitable for a home with children.");
                }
            }

            // Check compatibility with other pets.
            if (adopter.HasOtherPets)
            {
                if (requirement.GoodWithOtherPets == null)
                {
                    result.NeedsReview = true;
                    result.Issues.Add(
                        "Compatibility with other pets is unknown.");
                }
                else if (requirement.GoodWithOtherPets == false)
                {
                    result.Passed = false;
                    result.Issues.Add(
                        "This animal is not suitable for a home with other pets.");
                }
            }

            // Check minimum experience only when the animal
            // actually has a minimum experience requirement.
            if (!string.IsNullOrWhiteSpace(
                requirement.MinimumExperience))
            {
                int adopterExperience =
                    GetExperienceRank(adopter.ExperienceLevel);

                int requiredExperience =
                    GetExperienceRank(requirement.MinimumExperience);

                if (adopterExperience == 0 || requiredExperience == 0)
                {
                    result.NeedsReview = true;
                    result.Issues.Add(
                        "Adopter or animal experience requirements need verification.");
                }
                else if (adopterExperience < requiredExperience)
                {
                    result.Passed = false;
                    result.Issues.Add(
                        "The adopter does not meet the minimum experience requirement.");
                }
            }

            return result;
        }

        private int GetExperienceRank(string experience)
        {
            if (string.IsNullOrWhiteSpace(experience))
                return 0;

            switch (experience.Trim().ToLowerInvariant())
            {
                case "beginner":
                    return 1;

                case "intermediate":
                    return 2;

                case "experienced":
                    return 3;

                default:
                    return 0;
            }
        }
    }
}
