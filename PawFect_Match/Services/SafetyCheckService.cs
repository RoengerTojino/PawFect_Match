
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

            // Check for missing information
            if (adopter == null)
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Adopter information is missing.");
            }

            if (requirement == null)
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Animal requirements are missing.");
            }

            if (result.NeedsReview)
                return result;

            // Requirements must be verified first
            if (!requirement.RequirementsVerified)
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Animal requirements have not been verified.");

                return result;
            }

            // Validate adopter information
            if (string.IsNullOrWhiteSpace(adopter.ExperienceLevel))
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Adopter experience level is missing.");
            }

            // Check fenced yard requirement
            if (requirement.RequiresFencedYard &&
                !adopter.HasFencedYard)
            {
                result.Issues.Add(
                    "This animal requires a fenced yard.");
            }

            // Check children compatibility
            if (adopter.HasChildren &&
                !requirement.GoodWithChildren)
            {
                result.Issues.Add(
                    "This animal is not marked as suitable for children.");
            }

            // Check other pets compatibility
            if (adopter.HasOtherPets &&
                !requirement.GoodWithOtherPets)
            {
                result.Issues.Add(
                    "This animal is not marked as suitable for other pets.");
            }

            // Check minimum experience requirement
            if (!string.IsNullOrWhiteSpace(
                requirement.MinimumExperience))
            {
                int requiredLevel =
                    GetExperienceRank(
                        requirement.MinimumExperience);

                int adopterLevel =
                    GetExperienceRank(
                        adopter.ExperienceLevel);

                if (requiredLevel == 0)
                {
                    result.NeedsReview = true;
                    result.Issues.Add(
                        "Animal minimum experience requirement needs administrator review.");
                }
                else if (adopterLevel == 0)
                {
                    result.NeedsReview = true;
                    result.Issues.Add(
                        "Adopter experience level is invalid.");
                }
                else if (adopterLevel < requiredLevel)
                {
                    result.Issues.Add(
                        "Adopter does not meet the minimum experience requirement.");
                }
            }
            else
            {
                result.NeedsReview = true;
                result.Issues.Add(
                    "Animal minimum experience requirement is missing.");
            }

            // Determine final safety result
            result.Passed =
                result.Issues.Count == 0 &&
                !result.NeedsReview;

            return result;
        }

        // Convert experience levels into numerical rankings
        private int GetExperienceRank(string level)
        {
            if (string.IsNullOrWhiteSpace(level))
                return 0;

            switch (level.Trim().ToLowerInvariant())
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
