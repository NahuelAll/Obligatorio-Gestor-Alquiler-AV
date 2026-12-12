using AV.Data;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;

namespace AVManager.Desktop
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

            

            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            ConfigurationDB.CadenaConexion = configuration.GetConnectionString("AudiovisualesDB")
                ?? throw new InvalidOperationException("La cadena de conexion no se ha encontrado");

            ApplicationConfiguration.Initialize();
            Application.Run(new FrmMain());
        }
    }
}