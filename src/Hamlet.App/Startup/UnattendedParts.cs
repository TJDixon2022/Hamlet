using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Rig;
using Hamlet.RadioEngine.Transport;

namespace Hamlet.App.Startup;

/// <summary>
/// What recording with nobody there reaches outside Hamlet (work instruction 610). **THE APP GIVES THE REAL ONES AND NOTHING ELSE DOES**: without them no port is
/// looked for and nothing is added at sign-in, so a test or a tool can do neither by accident.
/// </summary>
/// <param name="Ports">The ports there are.</param>
/// <param name="Open">The radio on a port, not yet connected.</param>
/// <param name="SignIn">Hamlet's line in what opens at sign-in.</param>
/// <param name="Clock">The clock, in UTC.</param>
/// <param name="AtSignIn">Whether signing in opened this Hamlet.</param>
public sealed record UnattendedParts(
    Func<IReadOnlyList<string>> Ports, Func<string, (IRig Rig, ISerialPort? Port)> Open, SignInEntry SignIn, Func<DateTime> Clock, bool AtSignIn)
{
    /// <summary>The radio's sound where a test makes its own; the sound card he chose where null.</summary>
    public Func<IAudioSource?>? Sound { get; init; }

    /// <summary>How long one port may take to answer.</summary>
    public TimeSpan TryLimit { get; init; } = TimeSpan.FromSeconds(8);
}
