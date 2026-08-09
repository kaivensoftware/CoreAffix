using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace CoreAffix
{
    public partial class App : System.Windows.Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            DispatcherUnhandledException += App_DispatcherUnhandledException;

            try
            {
                if (e.Args.Any(arg => arg.Equals("/uninstall", StringComparison.OrdinalIgnoreCase) ||
                                      arg.Equals("-uninstall", StringComparison.OrdinalIgnoreCase)))
                {
                    int currentPid = Environment.ProcessId;
                    foreach (var proc in Process.GetProcessesByName("CoreAffix"))
                    {
                        if (proc.Id != currentPid)
                        {
                            try { proc.Kill(); proc.WaitForExit(1000); } catch { }
                        }
                    }

                    var uninstallWindow = new UninstallWindow();
                    uninstallWindow.Show();
                    return;
                }

                // Try to signal existing instance via EventWaitHandle
                try
                {
                    if (EventWaitHandle.TryOpenExisting("CoreAffix_Restore_Event", out var restoreEvent))
                    {
                        restoreEvent.Set();
                        restoreEvent.Dispose();
                        Shutdown();
                        return;
                    }
                }
                catch { }

                var mainWindow = new MainWindow();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"CoreAffix Startup Error:\n\n{ex.Message}\n\n{ex.StackTrace}",
                                "CoreAffix Error", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            System.Windows.MessageBox.Show($"Unhandled UI Exception:\n\n{e.Exception.Message}\n\n{e.Exception.StackTrace}",
                            "CoreAffix Error", MessageBoxButton.OK, MessageBoxImage.Error);
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                System.Windows.MessageBox.Show($"Unhandled Domain Exception:\n\n{ex.Message}\n\n{ex.StackTrace}",
                                "CoreAffix Fatal Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
