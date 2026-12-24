using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Hamlet.App.ViewModels;

namespace Hamlet.App.Views;

/// <summary>What Park and record caught (work instruction 607, task 4, HM-DEC-313).</summary>
public partial class CaughtWindow : Window
{
    /// <summary>Creates the window.</summary>
    public CaughtWindow() => InitializeComponent();

    private void OnClose(object? sender, RoutedEventArgs e) => Close();

    private void OnAddressLeft(object? sender, RoutedEventArgs e) => (DataContext as CaughtViewModel)?.UseAddress();

    private void OnAddressKey(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            (DataContext as CaughtViewModel)?.UseAddress();
        }
    }
}
