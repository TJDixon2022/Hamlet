using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Media;
using Hamlet.RadioEngine.Capture;

namespace Hamlet.App.Controls;

/// <summary>A recording's text, a doubted letter dimmed as the terminal dims it (work instruction 607, HM-DEC-309): backed is dark, the rest is faint.</summary>
public sealed class CaughtText : SelectableTextBlock
{
    /// <summary>The letters.</summary>
    public static readonly StyledProperty<IReadOnlyList<ParkLetter>?> LettersProperty = AvaloniaProperty.Register<CaughtText, IReadOnlyList<ParkLetter>?>(nameof(Letters));

    /// <summary>Whether there is more than these.</summary>
    public static readonly StyledProperty<bool> GoesOnProperty = AvaloniaProperty.Register<CaughtText, bool>(nameof(GoesOn));

    /// <summary>What a doubted letter is drawn in.</summary>
    public static readonly StyledProperty<IBrush?> DoubtedProperty = AvaloniaProperty.Register<CaughtText, IBrush?>(nameof(Doubted));

    static CaughtText()
    {
        LettersProperty.Changed.AddClassHandler<CaughtText>((c, _) => c.Write());
        GoesOnProperty.Changed.AddClassHandler<CaughtText>((c, _) => c.Write());
        DoubtedProperty.Changed.AddClassHandler<CaughtText>((c, _) => c.Write());
    }

    /// <summary>The letters.</summary>
    public IReadOnlyList<ParkLetter>? Letters
    {
        get => GetValue(LettersProperty);
        set => SetValue(LettersProperty, value);
    }

    /// <summary>Whether there is more than these.</summary>
    public bool GoesOn
    {
        get => GetValue(GoesOnProperty);
        set => SetValue(GoesOnProperty, value);
    }

    /// <summary>What a doubted letter is drawn in.</summary>
    public IBrush? Doubted
    {
        get => GetValue(DoubtedProperty);
        set => SetValue(DoubtedProperty, value);
    }

    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(SelectableTextBlock);

    private void Write()
    {
        var inlines = new InlineCollection();
        var text = string.Empty;
        var solid = true;

        void Flush()
        {
            if (text.Length > 0)
            {
                var run = new Run(text);

                if (!solid)
                {
                    run.Foreground = Doubted;
                }

                inlines.Add(run);
            }

            text = string.Empty;
        }

        foreach (var letter in Letters ?? [])
        {
            if (letter.T != " " && letter.Backed != solid)
            {
                Flush();
                solid = letter.Backed;
            }

            text += letter.T;
        }

        Flush();

        if (GoesOn)
        {
            inlines.Add(new Run(" …"));
        }

        Inlines = inlines;
    }
}
