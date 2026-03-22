using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NashGame.Business.DependencyResolver;
using NashGame.Shared.Utilities.Resolvers;
using PdfSharp.Fonts;

namespace NashGame.FormUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            IConfiguration configuration = new ConfigurationBuilder().SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

            var services = new ServiceCollection();
            services.AddNashGameServices(configuration);
            services.AddTransient<Form1>();

            var serviceProvider = services.BuildServiceProvider();
            GlobalFontSettings.FontResolver = new WindowsFontResolver();
            var loginForm = new LoginForm();
            if (loginForm.ShowDialog() != DialogResult.OK)
            {
                Application.Exit();
                return;
            }

            Application.Run(serviceProvider.GetRequiredService<Form1>());
        }
    }
}