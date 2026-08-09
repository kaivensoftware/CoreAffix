using System;
using System.Diagnostics;
using System.IO;

namespace CoreAffixSetup
{
    public static class ShortcutService
    {
        public static void CreateShortcut(string shortcutPath, string targetPath, string description, string? iconPath = null)
        {
            try
            {
                Type? shellType = Type.GetTypeFromProgID("WScript.Shell");
                if (shellType != null)
                {
                    dynamic shell = Activator.CreateInstance(shellType)!;
                    dynamic shortcut = shell.CreateShortcut(shortcutPath);
                    shortcut.TargetPath = targetPath;
                    shortcut.Description = description;
                    shortcut.WorkingDirectory = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrEmpty(iconPath))
                        shortcut.IconLocation = iconPath + ",0";
                    shortcut.Save();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[Shortcut] Error: {ex.Message}");
            }
        }
    }
}
