namespace FestivalManager.Data.Entities
{
    /// <summary>
    /// A crew member (stage, sound, security, volunteer...). Inherits the common fields
    /// from Person and adds pay and contracted working hours.
    /// </summary>
    public class Crew : Person
    {
        // Private backing field: the rate can only be changed through the HourlyRate property (encapsulation)
        private decimal _hourlyRate;

        /// <summary>
        /// Pay per hour. May be 0 (volunteers) but never negative; the setter rejects negative values.
        /// </summary>
        public decimal HourlyRate
        {
            get { return _hourlyRate; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(HourlyRate), "Hourly rate cannot be negative.");
                }
                _hourlyRate = value;
            }
        }

        /// <summary>Full-time or part-time contract.</summary>
        public EmploymentType EmploymentType { get; set; }

        /// <summary>Contracted hours per week (not actual hours worked; overtime is out of scope).</summary>
        public int WeeklyHours { get; set; }

        /// <summary>
        /// Runs the common checks of Person (base.Validate) and adds the crew rule:
        /// full-time 25-40 hours, part-time 1-24 hours per week (as stated in the brief).
        /// </summary>
        public override List<string> Validate()
        {
            List<string> errors = base.Validate();

            if (EmploymentType == EmploymentType.FullTime && (WeeklyHours < 25 || WeeklyHours > 40))
            {
                errors.Add("Full-time crew must work between 25 and 40 hours per week.");
            }
            if (EmploymentType == EmploymentType.PartTime && (WeeklyHours < 1 || WeeklyHours > 24))
            {
                errors.Add("Part-time crew must work between 1 and 24 hours per week.");
            }
            return errors;
        }

        /// <summary>Text for the Details column, e.g. "80,000/hour | FullTime | 40 h/week".</summary>
        public override string GetDetails()
        {
            return HourlyRate.ToString("N0") + "/hour | " + EmploymentType + " | " + WeeklyHours + " h/week";
        }
    }
}
