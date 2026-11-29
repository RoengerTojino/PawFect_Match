
using System.Collections.Generic;

namespace PawFect_Match.Models
{
    public class SafetyCheckResult
    {
        public bool Passed { get; set; }
        public bool NeedsReview { get; set; }
        public List<string> Issues { get; set; }

        public SafetyCheckResult()
        {
            // A safety check starts as passed.
            // Any detected safety issue can change this.
            Passed = true;

            NeedsReview = false;
            Issues = new List<string>();
        }
    }
}
