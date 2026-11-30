
using System;

namespace PawFect_Match.Models
{
    public class AdoptionHistory
    {
        public int AdoptionID { get; set; }
        public int ApplicationID { get; set; }
        public DateTime AdoptionDate { get; set; }
        public string Notes { get; set; }

        // Display information from related records.
        public string AnimalName { get; set; }
        public string Species { get; set; }
        public string AdopterName { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public string ReviewNotes { get; set; }

        public AdoptionHistory()
        {
            AdoptionDate = DateTime.Now;
            Notes = "";
            AnimalName = "";
            Species = "";
            AdopterName = "";
            ReviewNotes = "";
        }
    }
}
