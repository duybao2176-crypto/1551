namespace FestivalManager.Data.Entities
{
    /// <summary>
    /// Employment type of a crew member. The database stores the name as text
    /// ('FullTime' / 'PartTime') and a CHECK constraint only allows these two values.
    /// </summary>
    public enum EmploymentType
    {
        /// <summary>Contract of 25 to 40 hours per week.</summary>
        FullTime,

        /// <summary>Contract of 1 to 24 hours per week.</summary>
        PartTime
    }
}
