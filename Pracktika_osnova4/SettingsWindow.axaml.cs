using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using Pracktika_osnova4;

namespace project;

public partial class SettingsWindow : Window
{
    private Window target;

    public SettingsWindow(Window window)
    {
        InitializeComponent();
        target = window;
    }

    private void Window1_Click(object? sender, RoutedEventArgs e)
    {
        new MainWindow().Show();
        target.Close();
        Close();
    }

    private void Window2_Click(object? sender, RoutedEventArgs e)
    {
        new Window1().Show();
        target.Close();
        Close();
    }

    private void Window3_Click(object? sender, RoutedEventArgs e)
    {
        new Window2().Show();
        target.Close();
        Close();
    }

    private void Width500_Click(object? sender, RoutedEventArgs e)
    {
        target.Width = 500;
    }

    private void Width600_Click(object? sender, RoutedEventArgs e)
    {
        target.Width = 600;
    }

    private void Width700_Click(object? sender, RoutedEventArgs e)
    {
        target.Width = 700;
    }

    private void White_Click(object? sender, RoutedEventArgs e)
    {
        target.Background = Brushes.White;
    }

    private void Blue_Click(object? sender, RoutedEventArgs e)
    {
        target.Background = Brushes.LightBlue;
    }

    private void Yellow_Click(object? sender, RoutedEventArgs e)
    {
        target.Background = Brushes.Yellow;
    }

    private void Button_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}