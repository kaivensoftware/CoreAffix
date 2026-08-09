using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CoreAffix
{
    public class ProcessItem : INotifyPropertyChanged
    {
        private string _priority = "Normal";
        private long _affinityMask = 0;
        private string _affinityDescription = "All Cores";
        private long _memoryUsageBytes = 0;
        private string _memoryUsage = "0 MB";

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
        public bool IsSystemProcess { get; set; }

        public string Priority
        {
            get => _priority;
            set
            {
                if (_priority != value)
                {
                    _priority = value;
                    OnPropertyChanged();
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
                }
            }
        }

        public string AffinityDescription
        {
            get => _affinityDescription;
            set
            {
                if (_affinityDescription != value)
                {
                    _affinityDescription = value;
                    OnPropertyChanged();
                }
            }
        }

        public long MemoryUsageBytes
        {
            get => _memoryUsageBytes;
            set
            {
                if (_memoryUsageBytes != value)
                {
                    _memoryUsageBytes = value;
                    OnPropertyChanged();
                }
            }
        }

        public string MemoryUsage
        {
            get => _memoryUsage;
            set
            {
                if (_memoryUsage != value)
                {
                    _memoryUsage = value;
                    OnPropertyChanged();
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
