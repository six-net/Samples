// "Company © 2025. All rights reserved."

using System.Globalization;
using Microsoft.Extensions.DependencyInjection;
using Sixnet;
using Sixnet.Database.SQLite;
using Sixnet.Database.SqlServer;
using Sixnet.Development.Data;
using SixnetTest.Api.Controllers;

namespace SixnetTest.Management
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            SixnetApp.Run(args =>
            {
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("zh-Hans");
                Thread.CurrentThread.CurrentCulture = new CultureInfo("zh-Hans");
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();

                //var loginForm = new Login();
                //if (loginForm.ShowDialog() != DialogResult.Yes)
                //{
                //    return;
                //}

                Application.Run(new Main());
            }, options =>
            {
                options.TraceFrameworkLog = true;
                options.ConfigureService(svc =>
                {
                    svc.AddControllers()
                    .AddApplicationPart(typeof(HomeController).Assembly);
                });
                options.ConfigureData(dataOptions =>
                {
                    dataOptions.AddDatabaseProvider(SixnetDatabaseType.SQLite, new SixnetSqliteProvider());
                    dataOptions.AddDatabaseProvider(SixnetDatabaseType.SQLServer, new SixnetSqlServerProvider());
                    dataOptions.DefaultCommandTimeout = 86400;
                });
            });
        }
    }
}