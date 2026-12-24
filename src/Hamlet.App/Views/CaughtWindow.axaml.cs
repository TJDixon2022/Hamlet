using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Hamlet.App.Views;

/// <summary>What Park and record caught (work instruction 607, task 4, HM-DEC-313).</summary>
public partial class CaughtWindow : Window
{
    /// <summary>Creates the window.</summary>
    public CaughtWindow() => InitializeComponent();

    private void OnClose(object? sender, RoutedEventArgs e) => Close();
}
