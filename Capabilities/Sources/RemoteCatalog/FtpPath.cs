using System;
using System.Collections.Generic;

namespace SkyCD.SDK.Capabilities.Sources.RemoteCatalog;

/// <summary>Normalizes slash-separated paths used by remote catalog connectors.</summary>
public static class FtpPath
{
    /// <summary>Normalizes backslashes to slashes and collapses dot segments.</summary>
    /// <param name="path">Raw path, or null.</param>
    /// <returns>The absolute normalized path.</returns>
    public static string Normalize(string? path) =>
        NormalizeSlashSeparated(path?.Replace('\\', '/'));

    /// <summary>Normalizes an already slash-separated path.</summary>
    /// <param name="path">Raw slash-separated path, or null.</param>
    /// <returns>The absolute normalized path.</returns>
    public static string NormalizeSlashSeparated(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return "/";
        }

        var parts = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
        var stack = new List<string>(parts.Length);
        foreach (var part in parts)
        {
            if (part == ".")
            {
                continue;
            }

            if (part == "..")
            {
                if (stack.Count > 0)
                {
                    stack.RemoveAt(stack.Count - 1);
                }

                continue;
            }

            stack.Add(part);
        }

        return stack.Count == 0 ? "/" : "/" + string.Join("/", stack);
    }

    /// <summary>Combines a directory and a child name into a normalized path.</summary>
    /// <param name="directory">Parent directory.</param>
    /// <param name="name">Child name; an absolute name replaces the directory.</param>
    /// <returns>The combined normalized path.</returns>
    public static string Combine(string directory, string name)
    {
        if (string.IsNullOrEmpty(name) || name is "." or "..")
        {
            return Normalize(directory);
        }

        if (name.StartsWith('/'))
        {
            return Normalize(name);
        }

        var parent = Normalize(directory);
        return parent == "/" ? "/" + name : parent + "/" + name;
    }
}
