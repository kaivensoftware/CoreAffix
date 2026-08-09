using System;
using System.Windows;
using System.Windows.Threading;

namespace CoreAffixSetup
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            System.Windows.MessageBox.Show($"Setup UI Exception:\n\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                            "CoreAffix Setup Error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                System.Windows.MessageBox.Show($"Setup Fatal Exception:\n\n{ex.Message}\n\n{ex.StackTrace}",
                                "CoreAffix Setup Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
