namespace FestivalManager.Data.Entities
{
    /// <summary>
    /// A performer (artist, DJ, band) at the festival. Inherits the common fields
    /// from Person and adds a fee and one or more genres.
    /// </summary>
    public class Performer : Person
    {
        // Private backing field: the fee can only be changed through the Fee property (encapsulation)
        private decimal _fee;

        /// <summary>
        /// Performance fee. Must be greater than 0; the setter rejects invalid values
        /// so an object can never hold a negative or zero fee.
        /// </summary>
        public decimal Fee
        {
            get { return _fee; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Fee), "Fee must be greater than 0.");
                }
                _fee = value;
            }
        }

        /// <summary>Genres the performer plays (stored in the PerformerGenres link table).</summary>
        public List<Genre> Genres { get; set; } = new List<Genre>();

        /// <summary>
        /// Runs the common checks of Person (base.Validate) and adds the performer rules.
        /// Fee is checked again because a new Performer starts with Fee = 0 if the setter was never called.
        /// </summary>
        public override List<string> Validate()
        {
            List<string> errors = base.Validate();

            if (Fee <= 0)
            {
                errors.Add("Fee must be greater than 0.");
            }
            if (Genres.Count == 0)
            {
                errors.Add("Performer must have at least one genre.");
            }
            return errors;
        }

        /// <summary>Text for the Details column, e.g. "Fee: 15,000,000 | Genres: Pop, Rock".</summary>
        public override string GetDetails()
        {
            return "Fee: " + Fee.ToString("N0") + " | Genres: " + string.Join(", ", Genres.Select(g => g.Name));
        }
    }
}
