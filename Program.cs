using ServicosApp.Infra;

namespace ServicosApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureDI.Configure();
            ApplicationConfiguration.Initialize();
            Application.Run(new FormPrincipal());
        }
    }
}