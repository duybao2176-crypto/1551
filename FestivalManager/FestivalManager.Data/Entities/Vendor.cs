namespace FestivalManager.Data.Entities
{
    /// <summary>
    /// A vendor running a food or merchandise stall. Inherits the common fields from
    /// Person; the stall name is the person's FullName, so no second name field is needed.
    /// </summary>
    public class Vendor : Person
    {
        /// <summary>Product categories sold by the vendor (stored in the VendorCategories link table).</summary>
        public List<Category> Categories { get; set; } = new List<Category>();

        /// <summary>
        /// Runs the common checks of Person (base.Validate) and adds the vendor rule:
        /// at least one product category.
        /// </summary>
        public override List<string> Validate()
        {
            List<string> errors = base.Validate();
            if (Categories.Count == 0)
            {
                errors.Add("Vendor must have at least one product category.");
            }
            return errors;
        }

        /// <summary>Text for the Details column, e.g. "Categories: Food, Drinks".</summary>
        public override string GetDetails()
        {
            return "Categories: " + string.Join(", ", Categories.Select(c => c.Name));
        }
    }
}
