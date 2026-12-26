using System.Diagnostics;
using System.Globalization;

namespace Hamlet.RadioEngine.Tests.Cw.Measure;

/// <summary>The measure's command (work instruction 610): <c>dotnet run -c Release --project tools/Hamlet.CwMeasure -- practice</c>.</summary>
public static class CwMeasureCommand
{
    private const string Usage = """
        practice [--part air|made|banks]   score PRACTICE, everything Hamlet's reading has been worked on with
        practice --list                    write tests/fixtures/cw/PRACTICE.md
        practice --export <folder>         write the made hands and W1AW's stretches with their keys, for second_method.py to be measured on
        score <folder>                     score a folder of recordings, each x.wav with its x.key.txt
        exam holds <folder>                how many senders and letters an exam holds; reads no sound
        exam seal <folder>                 take what is new in it into the exam: fingerprints in tests/fixtures/cw/EXAM.md
        exam open <folder> --open-the-exam score it; the opening is written in the tree before anything is read

        --reader deepcw|learned|sequence   which of Hamlet's readers prints (deepcw)
        --move off|on|both                 whether unit 609's pitch move is on (off)
        --workers <n>                      how many sounds are read at once (8)
        """;

    /// <summary>Runs it.</summary>
    /// <param name="args">What was asked.</param>
    /// <param name="output">Where the table goes.</param>
    /// <param name="log">Where what is moving goes.</param>
    /// <returns>Nought where it was done.</returns>
    public static int Run(IReadOnlyList<string> args, TextWriter output, TextWriter log)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(log);

        try
        {
            return Do(args, output, log);
        }
        catch (AggregateException e)
        {
            log.WriteLine(e.InnerException!.Message);

            return 1;
        }
        catch (Exception e) when (e is ArgumentException or FormatException or IOException or UnauthorizedAccessException)
        {
            log.WriteLine(e.Message);

            return 1;
        }
    }

    private static int Do(IReadOnlyList<string> args, TextWriter output, TextWriter log)
    {
        string Option(string name, string otherwise, params string[] allowed)
        {
            var at = args.ToList().IndexOf("--" + name);
            var value = at < 0 ? otherwise : at + 1 < args.Count ? args[at + 1] : throw new ArgumentException($"--{name} says nothing");

            return allowed.Length == 0 || allowed.Contains(value) ? value : throw new ArgumentException($"--{name} is {string.Join(", ", allowed)}, not `{value}`");
        }

        var reader = Option("reader", "deepcw", "deepcw", "learned", "sequence") switch
        {
            "learned" => CwPrinting.Learned,
            "sequence" => CwPrinting.Sequence,
            _ => CwPrinting.DeepCw,
        };
        var settings = Option("move", "off", "off", "on", "both") switch
        {
            "on" => new[] { new CwSetting(reader, true) },
            "both" => [new CwSetting(reader, false), new CwSetting(reader, true)],
            _ => [new CwSetting(reader, false)],
        };
        var workers = int.Parse(Option("workers", "8"), CultureInfo.InvariantCulture);

        if (reader != CwPrinting.DeepCw && settings.Any(s => s.Moved))
        {
            throw new ArgumentException("the move is DeepCW's: no other reader hears it");
        }

        IReadOnlyDictionary<CwSetting, IReadOnlyList<CwSoundCount>> Read(IReadOnlyList<CwKeyedSound> sounds)
        {
            var clock = Stopwatch.StartNew();
            var done = 0;

            return CwMeasure.Read(sounds, settings, workers, name => log.WriteLine(string.Create(CultureInfo.InvariantCulture, $"{Interlocked.Increment(ref done)} of {sounds.Count * settings.Length} at {clock.Elapsed.TotalSeconds:0} s: {name}")));
        }

        void Score(IReadOnlyList<CwKeyedSound> sounds) => output.Write(CwMeasure.Table(Read(sounds)));

        switch (args.Count > 0 ? args[0] : null)
        {
            case "practice" when args.Contains("--list"):
                File.WriteAllText(Path.Combine(CwFixtures.Folder, "PRACTICE.md"), CwPractice.Document());
                return 0;

            case "practice" when args.Contains("--export"):
                output.WriteLine($"{CwPractice.Export(Option("export", string.Empty))} written");
                return 0;

            case "practice":
                Score(Option("part", "all", "all", "air", "made", "banks") switch
                {
                    "air" => CwPractice.OffAir(),
                    "made" => CwPractice.Fixtures(),
                    "banks" => CwPractice.Banks(),
                    _ => CwPractice.Sounds(),
                });
                return 0;

            case "score" when args.Count > 1:
                CwExam.OfTheTree().Refuse(args[1]);
                Score(CwKeyFolder.Read(args[1]));
                return 0;

            case "exam" when args.Count > 2 && args[1] == "holds":
                output.WriteLine(CwExam.Holding(args[2]));
                return 0;

            case "exam" when args.Count > 2 && args[1] == "seal":
                output.WriteLine($"{CwExam.OfTheTree().Seal(args[2], CwExam.Practice())} taken in");
                return 0;

            case "exam" when args.Count > 2 && args[1] == "open":
                if (!args.Contains(CwExam.Opens))
                {
                    throw new ArgumentException($"the exam is opened with {CwExam.Opens}, and each opening is written in the tree");
                }

                output.Write(CwExam.OfTheTree().Open(args[2], settings, DateTime.UtcNow, CwExam.Commit(), Read));
                return 0;

            default:
                log.WriteLine(Usage);
                return 2;
        }
    }
}
