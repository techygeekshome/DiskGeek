using System;
using System.IO;
using System.Linq;

namespace TechyGeeksHome.Common;

/// <summary>Decides whether to offer "See what's new": once, the first time an updated copy is opened.</summary>
public static class WhatsNew
{
    /// <summary>
    /// Notes the running version in a small file in <paramref name="folder"/>. True when that file
    /// named another version, or when there is no such file yet but the app has clearly been used
    /// before, because there is something in one of its folders.
    /// </summary>
    public static bool JustUpdated(string current, string folder, params string[] otherFolders)
    {
        try
        {
            var file = Path.Combine(folder, "last-version.txt");
            var last = File.Exists(file) ? File.ReadAllText(file).Trim() : null;
            if (last == current) return false;

            var usedBefore = last is not null || otherFolders.Append(folder)
                .Any(f => Directory.Exists(f) && Directory.EnumerateFileSystemEntries(f).Any());
            Directory.CreateDirectory(folder);
            File.WriteAllText(file, current);
            return usedBefore;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }
}
