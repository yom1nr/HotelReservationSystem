namespace HotelApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // ── Login ก่อน แล้วค่อยเปิด Dashboard ──
            var loginForm = new FormLogin();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MainDashboard(
                    loginForm.LoggedInStaffID,
                    loginForm.LoggedInName,
                    loginForm.LoggedInRole
                ));
            }
        }
    }
}