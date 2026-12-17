using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace Responsi;

public static class Dialog
{
    public static async Task<bool> ShowAsync(Window owner, string title, string message, bool confirm = false)
    {
        var result = false;
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Spacing = 8 };
        var window = new Window
        {
            Title = title,
            Width = 380,
            SizeToContent = SizeToContent.Height,
            CanResize = false,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            Content = new StackPanel
            {
                Margin = new Thickness(20),
                Spacing = 16,
                Children = { new TextBlock { Text = message, TextWrapping = TextWrapping.Wrap }, buttons }
            }
        };

        var ok = new Button { Content = confirm ? "Ya" : "OK", MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center, Classes = { "accent" } };
        ok.Click += (_, _) => { result = true; window.Close(); };
        buttons.Children.Add(ok);

        if (confirm)
        {
            var cancel = new Button { Content = "Tidak", MinWidth = 80, HorizontalContentAlignment = HorizontalAlignment.Center };
            cancel.Click += (_, _) => window.Close();
            buttons.Children.Add(cancel);
        }

        await window.ShowDialog(owner);
        return result;
    }
}
