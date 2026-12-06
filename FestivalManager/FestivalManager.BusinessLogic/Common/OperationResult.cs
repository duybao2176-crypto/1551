namespace FestivalManager.BusinessLogic.Common
{
    /// <summary>
    /// The answer a Controller gives back to the user interface after an action
    /// (add, edit, delete). The form only needs to show the message; it does not
    /// need to know how the action was carried out.
    /// </summary>
    public class OperationResult
    {
        /// <summary>True if the action was completed; false if it was rejected or failed.</summary>
        public bool Success { get; set; }

        /// <summary>A message that can be shown directly to the user (success text or the reason for failure).</summary>
        public string Message { get; set; } = string.Empty;
    }
}
