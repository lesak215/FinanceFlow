using System.Windows;
using FinanceFlow.Presenters;

namespace FinanceFlow
{
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var mainWindow = new MainWindow();
            var presenter = new MainPresenter(mainWindow);
            mainWindow.Show();
        }
    }
}