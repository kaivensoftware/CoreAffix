using Newtonsoft.Json;
using System.Collections.Generic;

namespace CoreAffix
{
    public class ProcessProfile
    {
        [JsonProperty("processName")]
        public string ProcessName { get; set; } = string.Empty;

        [JsonProperty("priority")]
        public string Priority { get; set; } = "Normal";

        [JsonProperty("affinityMask")]
        public long AffinityMask { get; set; }

        [JsonProperty("autoApply")]
        public bool AutoApply { get; set; } = true;
    }

    public class AppSettings
    {
        [JsonProperty("profiles")]
        public List<ProcessProfile> Profiles { get; set; } = new();

        [JsonProperty("autoRefreshSeconds")]
        public int AutoRefreshSeconds { get; set; } = 2;

        [JsonProperty("autoSave")]
        public bool AutoSave { get; set; } = true;

        [JsonProperty("autoSaveProfile")]
        public bool AutoSaveProfile { get; set; } = true;

        [JsonProperty("minimizeToTray")]
        public bool MinimizeToTray { get; set; } = true;

        [JsonProperty("startWithWindows")]
        public bool StartWithWindows { get; set; } = false;

        [JsonProperty("silentMode")]
        public bool SilentMode { get; set; } = false;

        [JsonProperty("showSystemProcesses")]
        public bool ShowSystemProcesses { get; set; } = false;

        [JsonProperty("checkForUpdates")]
        public bool CheckForUpdates { get; set; } = true;

        [JsonProperty("language")]
        public string Language { get; set; } = "en";

        [JsonProperty("windowX")]
        public double WindowX { get; set; } = 100;

        [JsonProperty("windowY")]
        public double WindowY { get; set; } = 100;

        [JsonProperty("windowWidth")]
        public double WindowWidth { get; set; } = 1100;

        [JsonProperty("windowHeight")]
        public double WindowHeight { get; set; } = 700;
    }
}
