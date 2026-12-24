using System.Runtime.InteropServices;

namespace Hamlet.RadioEngine.Capture;

/// <summary>
/// **THE PC DOES NOT SLEEP WHILE HAMLET RECORDS FOR HIM** (work instruction 607, HM-DEC-313), and may again the moment it stops. The screen may
/// go dark: only the computer is held.
/// </summary>
/// <remarks>
/// <para>Windows keeps the request per thread, so <see cref="Hold"/> and <see cref="Release"/> are called from one thread that lives as long as the
/// app, which is the screen's. A thread that ends takes its request with it, so a crash never leaves a PC that cannot sleep.</para>
/// <para>**WINDOWS ITSELF SAYS WHETHER IT TOOK IT**: the call answers with the request it replaces, so asking twice reads back what is in force.</para>
/// </remarks>
/// <param name="ask">The Windows call; a test gives its own.</param>
public sealed class KeepAwake(Func<uint, uint>? ask = null)
{
    /// <summary>The request stands until it is replaced.</summary>
    internal const uint Continuous = 0x80000000;

    /// <summary>The computer stays on.</summary>
    internal const uint SystemRequired = 0x00000001;

    private readonly Func<uint, uint> _ask = ask ?? SetThreadExecutionState;

    /// <summary>Whether the PC is being held awake: only where Windows took the request.</summary>
    public bool Holding { get; private set; }

    /// <summary>Hold the PC awake.</summary>
    /// <returns>Whether Windows took it.</returns>
    public bool Hold()
    {
        if (!Holding)
        {
            Holding = Ask(Continuous | SystemRequired) && InForce();
        }

        return Holding;
    }

    /// <summary>Let the PC sleep again.</summary>
    public void Release()
    {
        if (Holding)
        {
            Ask(Continuous);
            Holding = false;
        }
    }

    // Asked again, Windows answers with what the first asking left in force.
    private bool InForce()
    {
        try
        {
            return (_ask(Continuous | SystemRequired) & SystemRequired) != 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Nought is Windows refusing.
    private bool Ask(uint state)
    {
        try
        {
            return _ask(state) != 0;
        }
        catch (Exception)
        {
            // Never-throw (§8): off Windows there is no such call, and the recording goes on without it.
            return false;
        }
    }

    [DllImport("kernel32.dll")]
    private static extern uint SetThreadExecutionState(uint state);
}
