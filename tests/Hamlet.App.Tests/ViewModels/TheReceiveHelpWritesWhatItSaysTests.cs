using Hamlet.App.ViewModels;
using Hamlet.RadioEngine.Civ;
using Hamlet.RadioEngine.Rig;
using Xunit;

namespace Hamlet.App.Tests.ViewModels;

/// <summary>
/// **THE RECEIVE HELP WRITES WHAT IT SAYS** (nightshift 2026-12-08, task T-5; HM-DEC-084, HM-DEC-174). The panel that
/// offers to fix the receive settings, measured by coverage through the app line at 24 per cent of its lines: its own
/// commands were never run. A fake radio stands behind it, holding two fields and answering every write as told. Each
/// test records what the code does today.
/// </summary>
public sealed class TheReceiveHelpWritesWhatItSaysTests
{
    private static readonly DateTime Read = new(2026, 12, 8, 3, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ARadioNothingWasReadFromOffersNothingToChange()
    {
        var radio = new FakeRadio();
        var help = radio.Help();

        Assert.All(help.Rows, r => Assert.Equal("?", r.Mark));
        Assert.Equal("Nothing to change", help.ActionLabel);
        Assert.False(help.CanFix);
        Assert.False(help.FixAllCommand.CanExecute(null));
    }

    [Fact]
    public void OneWrongSettingIsOneThingAndTwoAreAll()
    {
        var radio = new FakeRadio { AutoNotch = 1 };

        Assert.Equal("Do that one thing", radio.Help().ActionLabel);
        Assert.Equal("→", Assert.Single(radio.Help().Rows, r => r.WouldChange).Mark);

        radio.NoiseReduction = 1;

        Assert.Equal("Do all 2", radio.Help().ActionLabel);
    }

    [Fact]
    public async Task FixingWritesEachWrongSettingRecordsWhatItWasAndSaysSo()
    {
        var radio = new FakeRadio { AutoNotch = 1, NoiseReduction = 1 };
        var announced = new List<SettingChange>();
        var help = radio.Help(announced.Add);

        await help.FixAllCommand.ExecuteAsync(null);

        Assert.Equal(
            new[] { (RigField.AutoNotch, 0), (RigField.NoiseReduction, 0) },
            radio.Writes.Select(w => (w.Write.Field, w.Value)));
        Assert.Equal(2, help.Changes.Count);
        Assert.True(help.HasChanges);
        Assert.Equal(RigField.NoiseReduction, help.Changes[0].Write.Field);
        Assert.All(help.Changes, c => Assert.Equal(1, c.Was));
        Assert.All(help.Changes, c => Assert.True(c.Confirmed));
        Assert.Equal(help.Changes.Reverse(), announced);
        Assert.False(help.IsWorking);
        Assert.Equal("Nothing to change", help.ActionLabel);
        Assert.Contains(help.Rows, r => r.Mark == "✓");
    }

    [Fact]
    public async Task ARefusedWriteIsStillRecordedAndTheRowStaysOnOffer()
    {
        var radio = new FakeRadio { AutoNotch = 1, Answer = RigWriteResult.Refused("CI-V FA") };
        var help = radio.Help();

        await help.ApplyOneCommand.ExecuteAsync(help.Rows.Single(r => r.WouldChange));

        var change = Assert.Single(help.Changes);

        Assert.Equal(RigWriteOutcome.Refused, change.Outcome);
        Assert.False(change.Confirmed);
        Assert.Equal("Do that one thing", help.ActionLabel);
    }

    [Fact]
    public async Task ApplyingARowThatChangesNothingWritesNothing()
    {
        var radio = new FakeRadio { AutoNotch = 0 };
        var help = radio.Help();

        await help.ApplyOneCommand.ExecuteAsync(null);
        await help.ApplyOneCommand.ExecuteAsync(help.Rows.Single(r => r.Suggestion.Write.Field == RigField.AutoNotch));

        Assert.Empty(radio.Writes);
        Assert.Empty(help.Changes);
    }

    [Fact]
    public async Task UndoWritesBackWhatItWasAndForgetsTheChangeOnlyWhenTheRadioTookIt()
    {
        var radio = new FakeRadio { AutoNotch = 1, NoiseReduction = 1 };
        var help = radio.Help();

        await help.FixAllCommand.ExecuteAsync(null);
        radio.Writes.Clear();

        radio.Answer = RigWriteResult.Refused("CI-V FA");
        await help.UndoAllCommand.ExecuteAsync(null);

        Assert.Equal(2, radio.Writes.Count);
        Assert.Equal(2, help.Changes.Count);

        radio.Answer = RigWriteResult.Confirmed("CI-V FB");
        radio.Writes.Clear();
        await help.UndoAllCommand.ExecuteAsync(null);

        Assert.Equal(
            new[] { (RigField.NoiseReduction, 1), (RigField.AutoNotch, 1) },
            radio.Writes.Select(w => (w.Write.Field, w.Value)));
        Assert.Empty(help.Changes);
        Assert.False(help.HasChanges);
        Assert.Equal("Do all 2", help.ActionLabel);
    }

    [Fact]
    public async Task AChangeWhoseOldValueWasNeverReadCannotBeUndone()
    {
        var radio = new FakeRadio();
        var help = radio.Help();
        var unread = new SettingChange(CivWrites.AutoNotch, null, 0, "test", RigWriteOutcome.Confirmed, Read);

        help.Changes.Add(unread);
        await help.UndoCommand.ExecuteAsync(unread);
        await help.UndoCommand.ExecuteAsync(null);

        Assert.Empty(radio.Writes);
        Assert.Single(help.Changes);
    }

    [Fact]
    public void AFieldTheModeOwnsIsLeftOutOfTheSuggestions()
    {
        var radio = new FakeRadio { AutoNotch = 1, NoiseReduction = 1 };
        var help = radio.Help(owned: new HashSet<RigField> { RigField.AutoNotch });
        var notch = help.Rows.Single(r => r.Suggestion.Write.Field == RigField.AutoNotch);

        Assert.False(notch.WouldChange);
        Assert.Equal("✓", notch.Mark);
        Assert.Contains("covered by what this mode states", notch.Says, StringComparison.Ordinal);
        Assert.Equal("Do that one thing", help.ActionLabel);
    }

    private sealed class FakeRadio
    {
        public int? AutoNotch { get; set; }

        public int? NoiseReduction { get; set; }

        public RigWriteResult Answer { get; set; } = RigWriteResult.Confirmed("CI-V FB");

        public List<(CivWrite Write, int Value)> Writes { get; } = new();

        public ReceiveHelpViewModel Help(Action<SettingChange>? announced = null, IReadOnlySet<RigField>? owned = null)
            => new(State, WriteAsync, announced, owned is null ? null : () => owned);

        private RigState State()
        {
            var values = new List<RigValue>();

            if (AutoNotch is { } notch)
            {
                values.Add(RigValue.Known(RigField.AutoNotch, notch, notch.ToString(), Read, "CI-V 16 41"));
            }

            if (NoiseReduction is { } nr)
            {
                values.Add(RigValue.Known(RigField.NoiseReduction, nr, nr.ToString(), Read, "CI-V 16 40"));
            }

            return RigState.Empty.With(values);
        }

        private Task<RigWriteResult> WriteAsync(CivWrite write, int value)
        {
            Writes.Add((write, value));

            if (Answer.Worked)
            {
                if (write.Field == RigField.AutoNotch)
                {
                    AutoNotch = value;
                }
                else if (write.Field == RigField.NoiseReduction)
                {
                    NoiseReduction = value;
                }
            }

            return Task.FromResult(Answer);
        }
    }
}
