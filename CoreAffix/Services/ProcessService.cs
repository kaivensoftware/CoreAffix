using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace CoreAffix
{
    public class ProcessService
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint processAccess, bool bInheritHandle, int processId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessAffinityMask(IntPtr hProcess, IntPtr dwProcessAffinityMask);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetProcessAffinityMask(IntPtr hProcess, out IntPtr lpProcessAffinityMask, out IntPtr lpSystemAffinityMask);

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint PROCESS_SET_INFORMATION = 0x0200;
        private const uint PROCESS_QUERY_INFORMATION = 0x0400;
        private const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;

        public int LogicalCoreCount => Environment.ProcessorCount;

        public async Task<List<ProcessItem>> GetProcessesAsync(bool includeSystem = false)
        {
            return await Task.Run(() =>
            {
                var list = new List<ProcessItem>();
                var processes = Process.GetProcesses();

                foreach (var p in processes)
                {
                    try
                    {
                        if (p.Id == 0 || p.Id == 4)
                        {
                            p.Dispose();
                            continue;
                        }

                        string name = p.ProcessName;
                        string path = "";
                        try { path = p.MainModule?.FileName ?? ""; } catch { }

                        bool isSys = IsSystemProcess(path, name);
                        if (!includeSystem && isSys)
                        {
                            p.Dispose();
                            continue;
                        }

                        long memory = 0;
                        try { memory = p.WorkingSet64; } catch { }

                        string priority = "Normal";
                        try { priority = p.PriorityClass.ToString(); } catch { }

                        long affinity = 0;
                        try { affinity = (long)p.ProcessorAffinity; } catch { }

                        list.Add(new ProcessItem
                        {
                            Id = p.Id,
                            Name = name,
                            Path = path,
                            IsSystemProcess = isSys,
                            Priority = priority,
                            AffinityMask = affinity,
                            AffinityDescription = FormatAffinity(affinity, LogicalCoreCount),
                            MemoryUsageBytes = memory,
                            MemoryUsage = FormatMemory(memory)
                        });
                    }
                    catch
                    {
                    }
                    finally
                    {
                        p.Dispose();
                    }
                }

                return list.OrderBy(x => x.Name).ToList();
            });
        }

        public bool SetPriority(int pid, ProcessPriorityClass priority)
        {
            try
            {
                using var p = Process.GetProcessById(pid);
                p.PriorityClass = priority;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool SetAffinity(int pid, long affinityMask)
        {
            try
            {
                IntPtr hProcess = OpenProcess(PROCESS_SET_INFORMATION | PROCESS_QUERY_INFORMATION, false, pid);
                if (hProcess == IntPtr.Zero)
                    hProcess = OpenProcess(PROCESS_SET_INFORMATION | PROCESS_QUERY_LIMITED_INFORMATION, false, pid);

                if (hProcess != IntPtr.Zero)
                {
                    bool result = SetProcessAffinityMask(hProcess, (IntPtr)affinityMask);
                    CloseHandle(hProcess);
                    return result;
                }

                using var p = Process.GetProcessById(pid);
                p.ProcessorAffinity = (IntPtr)affinityMask;
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static bool IsSystemProcess(string path, string name)
        {
            if (string.IsNullOrEmpty(path)) return true;
            string sysDir = Environment.GetFolderPath(Environment.SpecialFolder.System);
            if (path.StartsWith(sysDir, StringComparison.OrdinalIgnoreCase)) return true;

            string[] sysNames = { "svchost", "csrss", "lsass", "services", "smss", "wininit", "winlogon", "taskhostw", "explorer", "dwmL" };
            return sysNames.Contains(name.ToLowerInvariant());
        }

        public static string FormatAffinity(long mask, int coreCount)
        {
            if (mask == 0) return "None";
            long allCoresMask = (1L << Math.Min(coreCount, 63)) - 1;
            if (mask == allCoresMask) return "All Cores";

            var activeCores = new List<int>();
            for (int i = 0; i < coreCount; i++)
            {
                if ((mask & (1L << i)) != 0) activeCores.Add(i);
            }

            if (activeCores.Count == 0) return "None";
            if (activeCores.Count <= 4) return string.Join(", ", activeCores.Select(c => $"CPU {c}"));
            return $"{activeCores.Count} Cores Selected";
        }

        public static string FormatMemory(long bytes)
        {
            if (bytes <= 0) return "0 MB";
            double mb = bytes / (1024.0 * 1024.0);
            if (mb < 1024) return $"{mb:F1} MB";
            return $"{mb / 1024.0:F2} GB";
        }
    }
}
