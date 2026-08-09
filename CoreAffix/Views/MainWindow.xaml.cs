using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Application = System.Windows.Application;

namespace CoreAffix
{
    public partial class MainWindow : Window
    {
        [DllImport("kernel32.dll")]
        private static extern bool SetProcessWorkingSetSize(IntPtr hProcess, IntPtr dwMinimumWorkingSetSize, IntPtr dwMaximumWorkingSetSize);

        private readonly MainViewModel _vm;
        private readonly SettingsService _settingsService;
        private bool _isExplicitExit;
        private TrayIconService? _trayIcon;
        private EventWaitHandle? _restoreEvent;
        private bool _isListening;

        public MainWindow()
        {
            InitializeComponent();

            var processService = new ProcessService();
            _settingsService = new SettingsService();
            _vm = new MainViewModel(processService, _settingsService);
            DataContext = _vm;

            var settings = _settingsService.Settings;
            if (settings.WindowWidth > 300) Width = settings.WindowWidth;
            if (settings.WindowHeight > 300) Height = settings.WindowHeight;
            if (settings.WindowX >= 0) Left = settings.WindowX;
            if (settings.WindowY >= 0) Top = settings.WindowY;

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.SilentMode))
                {
                    UpdateSilentModeState();
                }
            };

            Loaded += (_, __) =>
            {
                StartSingleInstanceListener();
                UpdateSilentModeState();
            };
        }

        private void StartSingleInstanceListener()
        {
            if (_isListening) return;
            _isListening = true;

            try
            {
                _restoreEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "CoreAffix_Restore_Event");
                Task.Run(() =>
                {
                    while (_isListening && _restoreEvent != null)
                    {
                        try
                        {
                            if (_restoreEvent.WaitOne())
                            {
                                Dispatcher.Invoke(() =>
                                {
                                    if (_vm.SilentMode)
                                    {
                                        _vm.SilentMode = false;
                                    }
                                    RestoreFromTray();
                                });
                            }
                        }
                        catch { }
                    }
                });
            }
            catch { }
        }

        private void UpdateSilentModeState()
        {
            if (_vm.SilentMode)
            {
                // Silent Mode: Hide Window, Hide Taskbar Icon AND Remove Tray Icon completely
                _trayIcon?.Dispose();
                _trayIcon = null;
                Hide();
                ShowInTaskbar = false;
                TrimWorkingSetMemory();
            }
            else
            {
                // Normal Mode: Restore System Tray Icon
                if (_trayIcon == null)
                {
                    InitNotifyIcon();
                }
            }
        }

        private void InitNotifyIcon()
        {
            try
            {
                if (_trayIcon == null)
                {
                    _trayIcon = new TrayIconService(this, "CoreAffix Process Manager");
                    _trayIcon.TrayIconClicked += RestoreFromTray;
                    _trayIcon.QuitRequested += ExitApplication;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Tray] Init error: {ex.Message}");
            }
        }

        public void RestoreFromTray()
        {
            Show();
            WindowState = WindowState.Normal;
            ShowInTaskbar = true;
            Activate();
            Topmost = true;
            Topmost = false;
            Focus();
        }

        private void MinimizeToTray()
        {
            if (_vm.SilentMode)
            {
                _trayIcon?.Dispose();
                _trayIcon = null;
            }
            Hide();
            ShowInTaskbar = false;
            TrimWorkingSetMemory();
        }

        private static void TrimWorkingSetMemory()
        {
            try
            {
                GC.Collect(2, GCCollectionMode.Forced, true, true);
                GC.WaitForPendingFinalizers();
                GC.Collect(2, GCCollectionMode.Forced, true, true);
                SetProcessWorkingSetSize(Process.GetCurrentProcess().Handle, (IntPtr)(-1), (IntPtr)(-1));
            }
            catch { }
        }

        public void ExitApplication()
        {
            _isExplicitExit = true;
            _isListening = false;
            _restoreEvent?.Dispose();
            _trayIcon?.Dispose();
            Application.Current.Shutdown();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            MinimizeToTray();
        }

        private void Maximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            SaveWindowState();
            MinimizeToTray();
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            SaveWindowState();
            if (!_isExplicitExit)
            {
                e.Cancel = true;
                MinimizeToTray();
            }
            else
            {
                _isListening = false;
                _restoreEvent?.Dispose();
                _trayIcon?.Dispose();
                base.OnClosing(e);
            }
        }

        private void SaveWindowState()
        {
            if (_settingsService != null)
            {
                _settingsService.Settings.WindowX = Left;
                _settingsService.Settings.WindowY = Top;
                _settingsService.Settings.WindowWidth = Width;
                _settingsService.Settings.WindowHeight = Height;
                _settingsService.Save();
            }
        }

        private void TabProcesses_Click(object sender, RoutedEventArgs e) => _vm.SelectedTab = "Processes";
        private void TabProfiles_Click(object sender, RoutedEventArgs e) => _vm.SelectedTab = "Profiles";
        private void TabSettings_Click(object sender, RoutedEventArgs e) => _vm.SelectedTab = "Settings";

        private void PresetAll_Click(object sender, RoutedEventArgs e) => _vm.SelectAllCores();
        private void PresetF2_Click(object sender, RoutedEventArgs e) => _vm.SelectFirstTwoCores();
        private void PresetL2_Click(object sender, RoutedEventArgs e) => _vm.SelectLastTwoCores();
        private void PresetPCores_Click(object sender, RoutedEventArgs e) => _vm.SelectPCores();
        private void PresetECores_Click(object sender, RoutedEventArgs e) => _vm.SelectECores();

        private void SaveProfile_Click(object sender, RoutedEventArgs e) => _vm.SaveProfile();
        private void RemoveProfile_Click(object sender, RoutedEventArgs e) => _vm.RemoveProfile();

        private void DeleteProfileItem_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string processName)
            {
                _vm.RemoveProfileByName(processName);
            }
        }

        private void Header_Name_Click(object sender, RoutedEventArgs e) => _vm.SortByColumn("Name");
        private void Header_Pid_Click(object sender, RoutedEventArgs e) => _vm.SortByColumn("Pid");
        private void Header_Priority_Click(object sender, RoutedEventArgs e) => _vm.SortByColumn("Priority");
        private void Header_Memory_Click(object sender, RoutedEventArgs e) => _vm.SortByColumn("Memory");
        private void Header_Affinity_Click(object sender, RoutedEventArgs e) => _vm.SortByColumn("Affinity");
    }
}
