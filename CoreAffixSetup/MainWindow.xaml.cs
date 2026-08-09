using Microsoft.Win32;
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CoreAffixSetup
{
    public partial class MainWindow : Window
    {
        private string _targetDirectory;

        public MainWindow()
        {
            InitializeComponent();

            _targetDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CoreAffix");

            PathTextBox.Text = _targetDirectory;
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new System.Windows.Forms.FolderBrowserDialog
            {
                Description = "Select Installation Folder for CoreAffix",
                SelectedPath = _targetDirectory,
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _targetDirectory = dialog.SelectedPath;
                PathTextBox.Text = _targetDirectory;
            }
        }

        private async void Install_Click(object sender, RoutedEventArgs e)
        {
            _targetDirectory = PathTextBox.Text.Trim();
            if (string.IsNullOrEmpty(_targetDirectory)) return;

            ConfigPanel.Visibility = Visibility.Collapsed;
            ProgressPanel.Visibility = Visibility.Visible;
            CancelButton.IsEnabled = false;
            InstallButton.IsEnabled = false;

            bool addStartMenu = StartMenuCheckBox.IsChecked == true;
            bool addDesktop = DesktopCheckBox.IsChecked == true;

            await Task.Run(() => PerformInstallation(_targetDirectory, addStartMenu, addDesktop));

            ProgressPanel.Visibility = Visibility.Collapsed;
            CompletePanel.Visibility = Visibility.Visible;
            InstalledPathTextBlock.Text = $"Installed to: {_targetDirectory}";

            InstallButton.Visibility = Visibility.Collapsed;
            CancelButton.Visibility = Visibility.Collapsed;
            FinishButton.Visibility = Visibility.Visible;
        }

        private void PerformInstallation(string installDir, bool addStartMenu, bool addDesktop)
        {
            try
            {
                // 1. Create installation directory
                Directory.CreateDirectory(installDir);

                // 2. Extract embedded Payload.zip via seekable MemoryStream
                var asm = Assembly.GetExecutingAssembly();
                string resourceName = asm.GetManifestResourceNames()
                    .FirstOrDefault(n => n.EndsWith("Payload.zip", StringComparison.OrdinalIgnoreCase)) ?? "";

                if (!string.IsNullOrEmpty(resourceName))
                {
                    using (var manifestStream = asm.GetManifestResourceStream(resourceName))
                    {
                        if (manifestStream != null)
                        {
                            using (var ms = new MemoryStream())
                            {
                                manifestStream.CopyTo(ms);
                                ms.Position = 0;

                                using (var archive = new ZipArchive(ms, ZipArchiveMode.Read))
                                {
                                    archive.ExtractToDirectory(installDir, overwriteFiles: true);
                                }
                            }
                        }
                    }
                }
                else
                {
                    throw new InvalidOperationException("Embedded Payload.zip resource could not be found in installer assembly.");
                }

                string installedExe = Path.Combine(installDir, "CoreAffix.exe");

                // 3. Add Start Menu Shortcut
                if (addStartMenu)
                {
                    string startMenuFolder = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                    string shortcutPath = Path.Combine(startMenuFolder, "CoreAffix.lnk");
                    ShortcutService.CreateShortcut(shortcutPath, installedExe, "CoreAffix Process Priority & Affinity Manager", installedExe);
                }

                // 4. Add Desktop Shortcut
                if (addDesktop)
                {
                    string desktopFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                    string shortcutPath = Path.Combine(desktopFolder, "CoreAffix.lnk");
                    ShortcutService.CreateShortcut(shortcutPath, installedExe, "CoreAffix Process Priority & Affinity Manager", installedExe);
                }

                // 5. Register in Windows Installed Apps (Add/Remove Programs)
                RegisterUninstall(installDir, installedExe);
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    System.Windows.MessageBox.Show($"Installation error: {ex.Message}", "CoreAffix Setup Error", MessageBoxButton.OK, MessageBoxImage.Error);
                });
            }
        }

        private void RegisterUninstall(string installDir, string exePath)
        {
            try
            {
                using var key = Registry.CurrentUser.CreateSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\CoreAffix");
                if (key != null)
                {
                    key.SetValue("DisplayName", "CoreAffix Process Manager");
                    key.SetValue("DisplayVersion", "1.0.0");
                    key.SetValue("Publisher", "kaivensoftware");
                    key.SetValue("DisplayIcon", exePath);
                    key.SetValue("InstallLocation", installDir);
                    key.SetValue("UninstallString", $"\"{exePath}\" /uninstall");
                    key.SetValue("NoModify", 1);
                    key.SetValue("NoRepair", 1);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Registry] Uninstall registration error: {ex.Message}");
            }
        }

        private void Finish_Click(object sender, RoutedEventArgs e)
        {
            if (LaunchCheckBox.IsChecked == true)
            {
                string installedExe = Path.Combine(_targetDirectory, "CoreAffix.exe");
                if (File.Exists(installedExe))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = installedExe,
                        UseShellExecute = true
                    });
                }
            }
            Close();
        }
    }
}
