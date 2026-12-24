using System.Windows;
using System.Windows.Input;
using LocalPhotoPDF.Services;

namespace LocalPhotoPDF.Tests;

public sealed class ThemeSwapTests
{
    [Fact]
    public void ChoosingLight_ReplacesTheAppPalette_NotTheFrameworksOwnDictionary()
    {
        // The exact list a running app has: setting ThemeMode puts the framework's dictionary first.
        // Its name also ends in "Dark.xaml", and the old match took it for the palette, so Light
        // never took effect and its labels came out black on a dark window.
        OnStaThread(() =>
        {
            // Touching Application registers the pack:// scheme these addresses need.
            _ = Application.Current;
            var framework = Load("pack://application:,,,/PresentationFramework.Fluent;component/Themes/Fluent.Dark.xaml");
            var merged = new List<ResourceDictionary>
            {
                framework,
                Load("pack://application:,,,/LocalPhotoPDF;component/Themes/Dark.xaml"),
            };
            var light = Load("pack://application:,,,/LocalPhotoPDF;component/Themes/Light.xaml");

            ThemeService.SwapPalette(merged, light);

            Assert.Equal([framework, light], merged);
        });
    }

    [Theory]
    [InlineData(Key.System, Key.Up, Key.Up)]
    [InlineData(Key.System, Key.Down, Key.Down)]
    [InlineData(Key.Delete, Key.None, Key.Delete)]
    public void AltArrow_IsReadFromTheSystemKey(Key key, Key systemKey, Key expected)
    {
        // WPF reports Key.System for anything pressed with Alt, so matching e.Key against Up and
        // Down never succeeded and the documented Alt+arrow shortcut did nothing.
        Assert.Equal(expected, MainWindow.PressedKey(key, systemKey));
    }

    private static ResourceDictionary Load(string address) => new() { Source = new Uri(address) };

    private static void OnStaThread(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception exception)
            {
                failure = exception;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (failure is not null)
        {
            throw new InvalidOperationException("The STA work failed.", failure);
        }
    }
}
