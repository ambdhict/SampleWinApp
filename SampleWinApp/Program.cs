using BusinessLogic;
using BusinessLogic.Data;
using BusinessLogic.Interface;
using BusinessLogic.Repository;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace SampleWinApp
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

            var host = CreateHostBuilder().Build();
            var form = host.Services.GetRequiredService<Form1>();

            Application.Run(form);
        }

        static IHostBuilder CreateHostBuilder() =>
           Host.CreateDefaultBuilder()
               .ConfigureServices((context, services) =>
               {
                   // Register services
                   //services.AddSingleton<OrderProcessor>();
                   services.AddScoped<IBase, Base>();
                   services.AddScoped<Repository>(); // concrete, no interface

                   // Register forms
                   services.AddTransient<Form1>();
               });
    }
}