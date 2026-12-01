using Microsoft.Extensions.Configuration;
using Serilog;
using VehicleManagement.Core.Services;
using VehicleManagement.Data.Connection;
using VehicleManagement.Data.Repositories;
using VehicleManagement.UI.Forms;

namespace VehicleManagement.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ConfigureLogging();
            ApplicationConfiguration.Initialize();
            ConfigureGlobalExceptionHandling();

            try
            {
                var connectionString = LoadConnectionString();

                var factory = new DbConnectionFactory(connectionString);
                var brandService = new BrandService(new BrandRepository(factory));
                var vehicleService = new VehicleService(new VehicleRepository(factory));

                Log.Information("Application started.");
                Application.Run(new MainForm(brandService, vehicleService));
            }
            catch (Exception exception)
            {
                Log.Fatal(exception, "Application failed to start.");
                MessageBox.Show(
                    exception.Message,
                    "Startup error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Log.CloseAndFlush();
            }
        }

        private static void ConfigureLogging()
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.File(Path.Combine(AppContext.BaseDirectory, "logs", "log-.txt"), rollingInterval: RollingInterval.Day)
                .CreateLogger();
        }

        private static string LoadConnectionString()
        {
            IConfigurationRoot configuration;

            try
            {
                configuration = new ConfigurationBuilder()
                    .SetBasePath(AppContext.BaseDirectory)
                    .AddJsonFile("appsettings.json", optional: false)
                    .AddEnvironmentVariables()
                    .Build();
            }
            catch (FileNotFoundException exception)
            {
                throw new InvalidOperationException("Configuration file not found.", exception);
            }

            var connectionString = configuration.GetConnectionString("Default");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("Connection string 'Default' is missing in appsettings.json.");
            }

            return connectionString;
        }

        private static void ConfigureGlobalExceptionHandling()
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

            Application.ThreadException += (_, e) =>
            {
                Log.Error(e.Exception, "Unhandled UI exception");
                MessageBox.Show(
                    "An unexpected error occurred.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (_, e) =>
            {
                Log.Fatal(e.ExceptionObject as Exception, "Unhandled domain exception.");
                Log.CloseAndFlush();
            };
        }
    }
}