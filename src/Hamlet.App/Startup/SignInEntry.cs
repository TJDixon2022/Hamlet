using Microsoft.Win32;

namespace Hamlet.App.Startup;

/// <summary>Where Windows keeps what opens at sign-in, by name; a test gives its own (work instruction 610).</summary>
public interface ISignInList
{
    /// <summary>What a name opens, or null.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The command.</returns>
    string? Read(string name);

    /// <summary>Add a name or change it.</summary>
    /// <param name="name">The name.</param>
    /// <param name="command">What it opens.</param>
    void Write(string name, string command);

    /// <summary>Take a name away.</summary>
    /// <param name="name">The name.</param>
    void Remove(string name);
}

/// <summary>His own account's list in the registry, which asks nobody for permission and touches no other account.</summary>
public sealed class WindowsSignInList : ISignInList
{
    private const string Key = @"Software\Microsoft\Windows\CurrentVersion\Run";

    /// <inheritdoc/>
    public string? Read(string name)
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        using var key = Registry.CurrentUser.OpenSubKey(Key);

        return key?.GetValue(name) as string;
    }

    /// <inheritdoc/>
    public void Write(string name, string command)
    {
        if (OperatingSystem.IsWindows())
        {
            using var key = Registry.CurrentUser.CreateSubKey(Key);

            key.SetValue(name, command);
        }
    }

    /// <inheritdoc/>
    public void Remove(string name)
    {
        if (OperatingSystem.IsWindows())
        {
            using var key = Registry.CurrentUser.OpenSubKey(Key, writable: true);

            key?.DeleteValue(name, throwOnMissingValue: false);
        }
    }
}

/// <summary>
/// **HAMLET OPENS WHEN HE SIGNS IN, WHERE HE WANTS IT TO** (work instruction 610, HM-DEC-316): one line in his own account's list, and taken away again when the
/// setting is switched off.
/// </summary>
/// <param name="list">The list.</param>
/// <param name="program">Hamlet's own file, or null where it is not known.</param>
public sealed class SignInEntry(ISignInList list, string? program)
{
    /// <summary>What the line is called.</summary>
    public const string Name = "Hamlet";

    /// <summary>What Hamlet is told when signing in opened it.</summary>
    public const string Argument = "--at-sign-in";

    /// <summary>Make the list say what the setting says. A Hamlet that was moved or updated corrects its own line.</summary>
    /// <param name="on">The setting.</param>
    /// <returns>Whether the list now says it.</returns>
    public bool Set(bool on)
    {
        try
        {
            var there = list.Read(Name);

            if (!on)
            {
                if (there is not null)
                {
                    list.Remove(Name);
                }

                return list.Read(Name) is null;
            }

            // Run by a tool, the file is the tool's and not Hamlet's.
            if (program is null || !Path.GetFileNameWithoutExtension(program).StartsWith(Name, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            var wanted = $"\"{program}\" {Argument}";

            if (there != wanted)
            {
                list.Write(Name, wanted);
            }

            return list.Read(Name) == wanted;
        }
        catch (Exception)
        {
            // Never-throw (§8): a list Windows will not have changed is said on screen, and Hamlet goes on.
            return false;
        }
    }
}
