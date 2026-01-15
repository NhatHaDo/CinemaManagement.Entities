using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CinemaManagement.Entities;
using CinemaManagement.DAL.UnitOfWork;
using CinemaManagement.BLL.Services;
using System;
using System.IO;
using System.Windows.Forms;

namespace CinemaManagement.UI
{
    internal static class Program
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        [STAThread]
        static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Setup Configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Setup Dependency Injection
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            ServiceProvider = services.BuildServiceProvider();

            // Run app
            Application.Run(ServiceProvider.GetRequiredService<frmLogin>());
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CinemaDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("CinemaDB")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IMovieService, MovieService>();
            services.AddScoped<IShowtimeService, ShowtimeService>();
            services.AddScoped<ITicketService, TicketService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IRoomService, RoomService>();
            services.AddScoped<IReportService, ReportService>();

            services.AddTransient<frmLogin>();
            services.AddTransient<frmMain>();
            services.AddTransient<frmMovieManagement>();
            services.AddTransient<frmMovieAddEdit>();
            services.AddTransient<frmShowtimeManagement>();
            services.AddTransient<frmShowtimeAddEdit>();
            services.AddTransient<frmTicketSale>();
            services.AddTransient<frmTicketManagement>();
            services.AddTransient<frmReportRevenue>();
        }
    }
}