namespace FestivalManager.WindowsForm
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application: opens the main participant screen.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Appearance only: one modern font for every window (see Forms/UiStyle.cs)
            Application.SetDefaultFont(new Font(Forms.UiStyle.BodyFontFamily, 9F));
            Application.Run(new Forms.MainForm());
        }
    }
}