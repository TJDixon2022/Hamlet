using Hamlet.RadioEngine.Audio;
using Hamlet.RadioEngine.Capture;
using Hamlet.RadioEngine.Tests.Cw;

namespace Hamlet.RadioEngine.Tests.Capture;

/// <summary>Made pieces as the recorder leaves them, and a sorter run over them on the test's own thread (work instruction 607).</summary>
public abstract class ParkPieces : ParkFolder
{
    private protected const int Rate = ParkRecorder.Rate;

    private protected static readonly ParkRadio At7055 = new(7_055_000, "CW", 500);

    private protected string Session => Path.Combine(Parked, "2026-12-24-020000");

    // Hiss, with calls laid over it where they are asked for.
    private protected static float[] Hiss(double seconds, params (double At, string Text)[] calls)
    {
        var random = new Random(607);
        var sound = Enumerable.Range(0, (int)(seconds * Rate)).Select(_ => (float)(0.1 * (random.NextDouble() - 0.5))).ToArray();

        foreach (var (at, text) in calls)
        {
            var call = TheDeepReaderTests.Call(Rate, text, noise: 0);

            for (var i = 0; i < call.Length && ((int)(at * Rate)) + i < sound.Length; i++)
            {
                sound[(int)(at * Rate) + i] += call[i];
            }
        }

        return sound;
    }

    // A session's pieces as the recorder leaves them, back to back.
    private protected List<ParkPiece> Lay(float[] sound, params int[] seconds)
    {
        var pieces = new List<ParkPiece>();
        var at = 0;

        foreach (var length in seconds)
        {
            var piece = new ParkPiece(pieces.Count + 1, at, at + (length * Rate), Now.AddSeconds(at / (double)Rate), At7055) { Folder = Session };

            WavAudio.Write(piece.WavPath, new MonoAudio(Rate, sound.AsSpan(at, length * Rate).ToArray()));
            File.WriteAllText(piece.PathOf(".txt"), $"the sheet of piece {piece.Number}");
            ParkFiles.Save(piece.PathOf(".json"), piece);
            pieces.Add(piece);
            at += length * Rate;
        }

        return pieces;
    }

    private protected ParkSorter Sort(IEnumerable<ParkPiece> pieces)
    {
        var sorter = new ParkSorter(Parked);

        foreach (var piece in pieces)
        {
            sorter.Add(piece);
        }

        sorter.End(Session);
        sorter.SortAll();

        return sorter;
    }

    private protected ParkKept Kept(string name) => ParkFiles.Load<ParkKept>(Path.Combine(Session, name + ".json"))!;

    // What was sent: hiss gives a letter now and then that neither check reading backs, in a word of its own.
    private protected static string Text(ParkKept kept)
    {
        var words = new List<string>();
        var word = new List<ParkLetter>();

        foreach (var letter in kept.Letters.Append(new ParkLetter(" ", 0, false, null)))
        {
            if (letter.T != " ")
            {
                word.Add(letter);
                continue;
            }

            if (word.Exists(l => l.Backed))
            {
                words.Add(string.Concat(word.Select(l => l.T)));
            }

            word.Clear();
        }

        return string.Join(' ', words);
    }
}
