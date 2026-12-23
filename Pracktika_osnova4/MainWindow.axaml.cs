using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using project;
using System.Globalization;

namespace Pracktika_osnova4;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string name = ProductNameBox.Text ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Error("Введите название товара!");
            return;
        }

        if (!int.TryParse(QuantityBox.Text, out int quantity)
            || quantity <= 0)
        {
            Error("Количество должно быть целым числом больше 0!");
            return;
        }

        if (!ReadPrice(PurchasePriceBox.Text, out double purchase)
            || purchase <= 0)
        {
            Error("Закупочная цена должна быть больше 0!");
            return;
        }

        if (!ReadPrice(SalePriceBox.Text, out double sale)
            || sale < 0)
        {
            Error("Цена продажи должна быть неотрицательной!");
            return;
        }

        double profit = sale - purchase;
        double totalProfit = profit * quantity;

        ResultText.Text =
            $"Товар: {name}\n" +
            $"Прибыль с одной единицы: {profit:F2} руб.";

        if (LossWarningCheckBox.IsChecked == true
    && totalProfit < 0)
        {
            ResultText.Text +=
                "\nВНИМАНИЕ! Продажа товара приносит убыток!";

            ResultText.Foreground = Brushes.Red;
        }


        ResultText.Foreground =
        profit < 0 ? Brushes.Red : Brushes.DarkGreen;
    }


    private bool ReadPrice(string? text, out double value)
    {
        text = (text ?? "").Replace(',', '.');

        return double.TryParse(
            text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value);
    }

    private void Error(string message)
    {
        ResultText.Text = message;
        ResultText.Foreground = Brushes.Red;
    }
    private async void OpenSettings_Click(object? sender, RoutedEventArgs e)
    {
        SettingsWindow settings = new SettingsWindow(this);
        await settings.ShowDialog(this);
    }

    private void Button_Click_1(object? sender, RoutedEventArgs e)
    {
        new MainWindow().Show();
        Close();
    }

    private void Button_Click_2(object? sender, RoutedEventArgs e)
    {
        new Window1().Show();
        Close();
    }

    private void Button_Click_3(object? sender, RoutedEventArgs e)
    {
        new Window2().Show();
        Close();
    }
}