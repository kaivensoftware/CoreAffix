using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CoreAffix
{
    public partial class UninstallWindow : Window
    {
        public UninstallWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }

        private async void Uninstall_Click(object sender, RoutedEventArgs e)
        {
            ConfirmPanel.Visibility = Visibility.Collapsed;
            ProgressPanel.Visibility = Visibility.Visible;
            CancelButton.IsEnabled = false;
            UninstallButton.IsEnabled = false;

            await Task.Run(() => PerformUninstallation());

            ProgressPanel.Visibility = Visibility.Collapsed;
            CompletePanel.Visibility = Visibility.Visible;

            UninstallButton.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
            CloseButton.Visibility = Visibility.Visible;
        }

        private void PerformUninstallation()
        {
            try
            {
                int currentPid = Environment.ProcessId;
                foreach (var proc in Process.GetProcessesByName("CoreAffix"))
                {
                    if (proc.Id != currentPid)
                    {
                        try { proc.Kill(); proc.WaitForExit(2000); } catch { }
                    }
                }

                // 1. Delete Start Menu shortcut
                string startMenuShortcut = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Programs),
                    "CoreAffix.lnk");
                if (File.Exists(startMenuShortcut))
                {
                    try { File.Delete(startMenuShortcut); } catch { }
                }

                // 2. Delete Desktop shortcut
                string desktopShortcut = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "CoreAffix.lnk");
                if (File.Exists(desktopShortcut))
                {
                    try { File.Delete(desktopShortcut); } catch { }
                }

                // 3. Remove Startup Registry Key
                try
                {
                    using var runKey = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                    runKey?.DeleteValue("CoreAffix", false);
                }
                catch { }

                // 4. Remove Uninstall Registry Key
                try
                {
                    Registry.CurrentUser.DeleteSubKeyTree(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\CoreAffix", false);
                }
                catch { }

                // 5. Remove App Subkeys in HKCU\Software\CoreAffix
                try
                {
                    Registry.CurrentUser.DeleteSubKeyTree(@"SOFTWARE\CoreAffix", false);
                }
                catch { }

                // 6. Delete AppData configuration folder
                string appDataFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "CoreAffix");
                if (Directory.Exists(appDataFolder))
                {
                    try { Directory.Delete(appDataFolder, true); } catch { }
                }

                // 7. Schedule self-deletion of LocalAppData directory after exit
                string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                string installFolder = Path.Combine(localAppData, "CoreAffix");

                if (installFolder.EndsWith(@"AppData\Local\CoreAffix", StringComparison.OrdinalIgnoreCase) &&
                    !installFolder.StartsWith(@"C:\Users\FSOS\CoreAffix", StringComparison.OrdinalIgnoreCase) &&
                    Directory.Exists(installFolder))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        Arguments = $"/c timeout /t 2 /nobreak & rmdir /s /q \"{installFolder}\"",
                        WindowStyle = ProcessWindowStyle.Hidden,
                        CreateNoWindow = true,
                        UseShellExecute = true
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Uninstall] Error: {ex.Message}");
            }
        }
    }
}
