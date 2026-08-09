using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace CoreAffix
{
    public class CoreToggleItem : INotifyPropertyChanged
    {
        private bool _isSelected;
        public int CoreIndex { get; }
        public string CoreName => $"CPU {CoreIndex}";
        private readonly MainViewModel _vm;

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                    _vm.UpdateAffinityFromToggles();
                }
            }
        }

        public CoreToggleItem(int coreIndex, MainViewModel vm)
        {
            CoreIndex = coreIndex;
            _vm = vm;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class ProfileDisplayItem : INotifyPropertyChanged
    {
        public ProcessProfile Profile { get; }
        public string ProcessName => Profile.ProcessName;
        public string Priority => Profile.Priority;
        public long AffinityMask => Profile.AffinityMask;
        public string AffinityDescription { get; }

        public ProfileDisplayItem(ProcessProfile profile, int coreCount)
        {
            Profile = profile;
            AffinityDescription = ProcessService.FormatAffinity(profile.AffinityMask, coreCount);
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly ProcessService _processService;
        private readonly SettingsService _settingsService;
        private readonly DispatcherTimer _refreshTimer;

        private ObservableCollection<ProcessItem> _processes = new();
        private ObservableCollection<ProfileDisplayItem> _profiles = new();
        private ProcessItem? _selectedProcess;

        private string _searchFilter = string.Empty;
        private bool _showSystemProcesses;
        private string _selectedTab = "Processes";

        private string _selectedPriority = "Normal";
        private long _affinityMask;
        private string _refreshIntervalDisplay = "5s";
        private int _autoRefreshSeconds = 5;
        private bool _hasProfile;
        private bool _autoSave = true;
        private bool _autoSaveProfile = true;
        private bool _minimizeToTray = true;
        private bool _startWithWindows;
        private bool _silentMode;
        private bool _checkForUpdates;

        private string _sortColumn = "Name";
        private bool _sortAscending = true;
        private bool _isInternalSelectionUpdate;

        private readonly ObservableCollection<CoreToggleItem> _coreToggles = new();

        public MainViewModel(ProcessService processService, SettingsService settingsService)
        {
            _processService = processService;
            _settingsService = settingsService;

            var settings = settingsService.Settings;
            _showSystemProcesses = settings.ShowSystemProcesses;
            _autoSave = settings.AutoSave;
            _autoSaveProfile = settings.AutoSaveProfile;
            _minimizeToTray = settings.MinimizeToTray;
            _startWithWindows = settings.StartWithWindows;
            _silentMode = settings.SilentMode;
            _checkForUpdates = settings.CheckForUpdates;
            _autoRefreshSeconds = 5; // 5-second CPU-optimized background engine watcher
            _refreshIntervalDisplay = $"{_autoRefreshSeconds}s";

            LocalizationService.Instance.CurrentLanguage = settings.Language;

            for (int i = 0; i < processService.LogicalCoreCount; i++)
                _coreToggles.Add(new CoreToggleItem(i, this));

            _refreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(5)
            };
            _refreshTimer.Tick += (_, __) => RefreshProcessesAsync();
            _refreshTimer.Start();

            LoadProfiles();
            _ = LoadProcessesAsync();
        }

        public LocalizationService Loc => LocalizationService.Instance;

        public string SelectedLanguage
        {
            get => _settingsService.Settings.Language;
            set
            {
                if (_settingsService.Settings.Language == value) return;
                _settingsService.Settings.Language = value;
                _settingsService.Save();
                LocalizationService.Instance.CurrentLanguage = value;
                OnPropertyChanged();
            }
        }

        public string SelectedTab
        {
            get => _selectedTab;
            set
            {
                if (_selectedTab != value)
                {
                    _selectedTab = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsProcessesTabSelected));
                    OnPropertyChanged(nameof(IsProfilesTabSelected));
                    OnPropertyChanged(nameof(IsSettingsTabSelected));
                }
            }
        }

        public bool IsProcessesTabSelected => _selectedTab == "Processes";
        public bool IsProfilesTabSelected => _selectedTab == "Profiles";
        public bool IsSettingsTabSelected => _selectedTab == "Settings";

        public ObservableCollection<ProcessItem> Processes
        {
            get => _processes;
            set { _processes = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ProfileDisplayItem> Profiles
        {
            get => _profiles;
            set { _profiles = value; OnPropertyChanged(); }
        }

        public ProcessItem? SelectedProcess
        {
            get => _selectedProcess;
            set
            {
                _selectedProcess = value;
                OnPropertyChanged();
                if (value != null)
                {
                    _isInternalSelectionUpdate = true;
                    SelectedPriority = value.Priority;
                    AffinityMask = value.AffinityMask;
                    UpdateTogglesFromMask(value.AffinityMask);
                    CheckHasProfile(value.Name);
                    _isInternalSelectionUpdate = false;
                }
            }
        }

        public string SearchFilter
        {
            get => _searchFilter;
            set
            {
                _searchFilter = value;
                OnPropertyChanged();
                _ = LoadProcessesAsync();
            }
        }

        public bool ShowSystemProcesses
        {
            get => _showSystemProcesses;
            set
            {
                if (_showSystemProcesses != value)
                {
                    _showSystemProcesses = value;
                    _settingsService.Settings.ShowSystemProcesses = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                    _ = LoadProcessesAsync();
                }
            }
        }

        public string SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                if (_selectedPriority != value)
                {
                    _selectedPriority = value;
                    OnPropertyChanged();
                    if (!_isInternalSelectionUpdate && SelectedProcess != null)
                    {
                        ApplyPriority();
                    }
                }
            }
        }

        public long AffinityMask
        {
            get => _affinityMask;
            set
            {
                if (_affinityMask != value)
                {
                    _affinityMask = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(AffinityDescription));
                    if (!_isInternalSelectionUpdate && SelectedProcess != null)
                    {
                        ApplyAffinity();
                    }
                }
            }
        }

        public string AffinityDescription => ProcessService.FormatAffinity(_affinityMask, _processService.LogicalCoreCount);

        public ObservableCollection<CoreToggleItem> CoreToggles => _coreToggles;

        public bool AutoSave
        {
            get => _autoSave;
            set
            {
                if (_autoSave != value)
                {
                    _autoSave = value;
                    _settingsService.Settings.AutoSave = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                }
            }
        }

        public bool AutoSaveProfile
        {
            get => _autoSaveProfile;
            set
            {
                if (_autoSaveProfile != value)
                {
                    _autoSaveProfile = value;
                    _settingsService.Settings.AutoSaveProfile = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                }
            }
        }

        public bool MinimizeToTray
        {
            get => _minimizeToTray;
            set
            {
                if (_minimizeToTray != value)
                {
                    _minimizeToTray = value;
                    _settingsService.Settings.MinimizeToTray = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                }
            }
        }

        public bool StartWithWindows
        {
            get => _startWithWindows;
            set
            {
                if (_startWithWindows != value)
                {
                    _startWithWindows = value;
                    _settingsService.Settings.StartWithWindows = value;
                    _settingsService.Save();
                    ConfigureStartupRegistry(value);
                    OnPropertyChanged();
                }
            }
        }

        public bool SilentMode
        {
            get => _silentMode;
            set
            {
                if (_silentMode != value)
                {
                    _silentMode = value;
                    _settingsService.Settings.SilentMode = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                }
            }
        }

        public bool CheckForUpdates
        {
            get => _checkForUpdates;
            set
            {
                if (_checkForUpdates != value)
                {
                    _checkForUpdates = value;
                    _settingsService.Settings.CheckForUpdates = value;
                    _settingsService.Save();
                    OnPropertyChanged();
                }
            }
        }

        public string RefreshIntervalDisplay => _refreshIntervalDisplay;

        public void SortByColumn(string column)
        {
            if (_sortColumn == column)
            {
                _sortAscending = !_sortAscending;
            }
            else
            {
                _sortColumn = column;
                _sortAscending = true;
            }

            _ = LoadProcessesAsync();
        }

        public async Task LoadProcessesAsync()
        {
            var rawList = await _processService.GetProcessesAsync(_showSystemProcesses);

            // Instant automatic background profile enforcement
            EnforceSavedProfiles(rawList);

            if (!string.IsNullOrWhiteSpace(_searchFilter))
            {
                rawList = rawList.Where(p => p.Name.Contains(_searchFilter, StringComparison.OrdinalIgnoreCase) ||
                                             p.Id.ToString().Contains(_searchFilter)).ToList();
            }

            rawList = _sortColumn switch
            {
                "Name" => _sortAscending ? rawList.OrderBy(p => p.Name).ToList() : rawList.OrderByDescending(p => p.Name).ToList(),
                "Pid" => _sortAscending ? rawList.OrderBy(p => p.Id).ToList() : rawList.OrderByDescending(p => p.Id).ToList(),
                "Priority" => _sortAscending ? rawList.OrderBy(p => p.Priority).ToList() : rawList.OrderByDescending(p => p.Priority).ToList(),
                "Memory" => _sortAscending ? rawList.OrderBy(p => p.MemoryUsageBytes).ToList() : rawList.OrderByDescending(p => p.MemoryUsageBytes).ToList(),
                "Affinity" => _sortAscending ? rawList.OrderBy(p => p.AffinityMask).ToList() : rawList.OrderByDescending(p => p.AffinityMask).ToList(),
                _ => rawList
            };

            int selectedPid = SelectedProcess?.Id ?? -1;

            Processes = new ObservableCollection<ProcessItem>(rawList);

            if (selectedPid > 0)
            {
                SelectedProcess = Processes.FirstOrDefault(p => p.Id == selectedPid);
            }
        }

        private async void RefreshProcessesAsync()
        {
            int selectedPid = SelectedProcess?.Id ?? -1;
            var newList = await _processService.GetProcessesAsync(_showSystemProcesses);

            // Instant automatic background profile enforcement
            EnforceSavedProfiles(newList);

            // If window is in background / silent mode, skip heavy UI collection re-renders
            if (_silentMode) return;

            var newMap = newList.ToDictionary(p => p.Id);

            var toRemove = Processes.Where(p => !newMap.ContainsKey(p.Id)).ToList();
            foreach (var r in toRemove) Processes.Remove(r);

            foreach (var newItem in newList)
            {
                var existing = Processes.FirstOrDefault(p => p.Id == newItem.Id);
                if (existing != null)
                {
                    existing.Priority = newItem.Priority;
                    existing.AffinityMask = newItem.AffinityMask;
                    existing.AffinityDescription = newItem.AffinityDescription;
                    existing.MemoryUsageBytes = newItem.MemoryUsageBytes;
                    existing.MemoryUsage = newItem.MemoryUsage;
                }
                else
                {
                    if (string.IsNullOrWhiteSpace(_searchFilter) || newItem.Name.Contains(_searchFilter, StringComparison.OrdinalIgnoreCase))
                    {
                        Processes.Add(newItem);
                    }
                }
            }

            if (selectedPid > 0)
            {
                SelectedProcess = Processes.FirstOrDefault(p => p.Id == selectedPid);
            }
        }

        private void EnforceSavedProfiles(List<ProcessItem> processList)
        {
            if (_settingsService.Settings.Profiles.Count == 0) return;

            var profileMap = _settingsService.Settings.Profiles
                .ToDictionary(p => p.ProcessName, StringComparer.OrdinalIgnoreCase);

            foreach (var proc in processList)
            {
                if (profileMap.TryGetValue(proc.Name, out var profile))
                {
                    if (profile.AutoApply)
                    {
                        if (Enum.TryParse<ProcessPriorityClass>(profile.Priority, true, out var prioClass) &&
                            proc.Priority != profile.Priority)
                        {
                            if (_processService.SetPriority(proc.Id, prioClass))
                            {
                                proc.Priority = profile.Priority;
                            }
                        }

                        if (profile.AffinityMask > 0 && proc.AffinityMask != profile.AffinityMask)
                        {
                            if (_processService.SetAffinity(proc.Id, profile.AffinityMask))
                            {
                                proc.AffinityMask = profile.AffinityMask;
                                proc.AffinityDescription = ProcessService.FormatAffinity(profile.AffinityMask, _processService.LogicalCoreCount);
                            }
                        }
                    }
                }
            }
        }

        public void ApplyPriority()
        {
            if (SelectedProcess == null) return;

            if (Enum.TryParse<ProcessPriorityClass>(_selectedPriority, true, out var prioClass))
            {
                bool success = _processService.SetPriority(SelectedProcess.Id, prioClass);
                if (success)
                {
                    SelectedProcess.Priority = _selectedPriority;
                    AutoSaveCurrentProfile();
                }
            }
        }

        public void ApplyAffinity()
        {
            if (SelectedProcess == null) return;

            bool success = _processService.SetAffinity(SelectedProcess.Id, _affinityMask);
            if (success)
            {
                SelectedProcess.AffinityMask = _affinityMask;
                SelectedProcess.AffinityDescription = ProcessService.FormatAffinity(_affinityMask, _processService.LogicalCoreCount);
                AutoSaveCurrentProfile();
            }
        }

        public void SelectAllCores()
        {
            long mask = (1L << Math.Min(_processService.LogicalCoreCount, 63)) - 1;
            AffinityMask = mask;
            UpdateTogglesFromMask(mask);
        }

        public void SelectFirstTwoCores()
        {
            long mask = (1L << Math.Min(2, _processService.LogicalCoreCount)) - 1;
            AffinityMask = mask;
            UpdateTogglesFromMask(mask);
        }

        public void SelectLastTwoCores()
        {
            int total = _processService.LogicalCoreCount;
            if (total < 2) { SelectAllCores(); return; }
            long mask = (1L << (total - 1)) | (1L << (total - 2));
            AffinityMask = mask;
            UpdateTogglesFromMask(mask);
        }

        public void SelectPCores()
        {
            int count = Math.Max(1, _processService.LogicalCoreCount / 2);
            long mask = (1L << count) - 1;
            AffinityMask = mask;
            UpdateTogglesFromMask(mask);
        }

        public void SelectECores()
        {
            int total = _processService.LogicalCoreCount;
            int pCount = Math.Max(1, total / 2);
            long mask = 0;
            for (int i = pCount; i < total; i++) mask |= (1L << i);
            AffinityMask = mask;
            UpdateTogglesFromMask(mask);
        }

        public void UpdateAffinityFromToggles()
        {
            long mask = 0;
            foreach (var t in _coreToggles)
            {
                if (t.IsSelected) mask |= (1L << t.CoreIndex);
            }
            AffinityMask = mask;
        }

        private void UpdateTogglesFromMask(long mask)
        {
            foreach (var t in _coreToggles)
            {
                t.IsSelected = (mask & (1L << t.CoreIndex)) != 0;
            }
        }

        private void AutoSaveCurrentProfile()
        {
            if (SelectedProcess == null) return;

            var existing = _settingsService.Settings.Profiles.FirstOrDefault(p => p.ProcessName.Equals(SelectedProcess.Name, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                existing = new ProcessProfile { ProcessName = SelectedProcess.Name };
                _settingsService.Settings.Profiles.Add(existing);
            }

            existing.Priority = _selectedPriority;
            existing.AffinityMask = _affinityMask;
            _settingsService.Save();

            LoadProfiles();
            CheckHasProfile(SelectedProcess.Name);
        }

        public void SaveProfile() => AutoSaveCurrentProfile();

        public void RemoveProfile()
        {
            if (SelectedProcess == null) return;

            _settingsService.Settings.Profiles.RemoveAll(p => p.ProcessName.Equals(SelectedProcess.Name, StringComparison.OrdinalIgnoreCase));
            _settingsService.Save();

            LoadProfiles();
            CheckHasProfile(SelectedProcess.Name);
        }

        public void RemoveProfileByName(string processName)
        {
            if (string.IsNullOrEmpty(processName)) return;

            _settingsService.Settings.Profiles.RemoveAll(p => p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
            _settingsService.Save();

            LoadProfiles();
            if (SelectedProcess != null) CheckHasProfile(SelectedProcess.Name);
        }

        private void LoadProfiles()
        {
            int coreCount = _processService.LogicalCoreCount;
            var list = _settingsService.Settings.Profiles
                .Select(p => new ProfileDisplayItem(p, coreCount))
                .ToList();

            Profiles = new ObservableCollection<ProfileDisplayItem>(list);
        }

        private void CheckHasProfile(string processName)
        {
            _hasProfile = _settingsService.Settings.Profiles.Any(p => p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
            OnPropertyChanged(nameof(HasProfile));
        }

        public bool HasProfile => _hasProfile;

        private static void ConfigureStartupRegistry(bool enable)
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
                if (key != null)
                {
                    string exePath = Process.GetCurrentProcess().MainModule?.FileName ?? "";
                    if (enable && !string.IsNullOrEmpty(exePath))
                    {
                        key.SetValue("CoreAffix", $"\"{exePath}\"");
                    }
                    else
                    {
                        key.DeleteValue("CoreAffix", false);
                    }
                }
            }
            catch { }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
