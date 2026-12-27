using System;
using System.Windows;
using PolesieDataValidation.Services;

namespace PolesieDataValidation;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Не завершать приложение при закрытии окна авторизации
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        try
        {
            AuthenticationService.EnsureInitialAdmin();

            var loginWindow = new LoginWindow();

            if (loginWindow.ShowDialog() != true)
            {
                Shutdown();
                return;
            }

            var mainWindow = new MainWindow();

            MainWindow = mainWindow;
            mainWindow.Show();

            // Теперь приложение закрывается вместе с главным окном
            ShutdownMode = ShutdownMode.OnMainWindowClose;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Ошибка запуска приложения:\n" + ex.Message,
                "Ошибка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            Shutdown();
        }
    }
}