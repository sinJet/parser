using Microsoft.Extensions.DependencyInjection;
using parserCbRf.Services;
using parserCbRf.ViewModels;
using parserCbRf.Views;
using System;
using System.Windows;

namespace parserCbRf
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            ConfigureServices();

            var mainWindow = new MainWindow();
            mainWindow.DataContext = ServiceProvider.GetService<MainViewModel>();
            mainWindow.Show();
        }

        private void ConfigureServices()
        {
            var services = new ServiceCollection();

            // Регистрация сервисов
            services.AddSingleton<IParserService, ParserService>();
            services.AddSingleton<ILoggerService, LoggerService>();

            // Регистрация ViewModels
            services.AddSingleton<MainViewModel>();

            ServiceProvider = services.BuildServiceProvider();
        }

        private void Application_DispatcherUnhandledException(object sender,
            System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show($"Произошла непредвиденная ошибка: {e.Exception.Message}",
                "Критическая ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            e.Handled = true;
        }
    }
}