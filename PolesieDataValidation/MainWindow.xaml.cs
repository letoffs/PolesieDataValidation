using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using PolesieDataValidation.Services;

namespace PolesieDataValidation;

public partial class MainWindow : Window
{
    private readonly ApiService _apiService;

    public MainWindow()
    {
        InitializeComponent();

        _apiService = new ApiService();
    }

    private void FullNameBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        ResultText.Text = string.Empty;
    }

    private async void GetDataButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var result = await _apiService.GetFullNameAsync("");

            if (result == null || string.IsNullOrWhiteSpace(result.Value))
            {
                ResultText.Text = "Сервер не вернул ФИО.";
                return;
            }

            FullNameBox.Text = result.Value;

            ResultText.Text = $"Получено ФИО из API: {result.Value}";
        }
        catch (HttpRequestException ex)
        {
            ResultText.Text = $"Ошибка получения данных: {ex.Message}";
        }
        catch (Exception ex)
        {
            ResultText.Text = $"Ошибка: {ex.Message}";
        }
    }

    private void ValidateButton_Click(object sender, RoutedEventArgs e)
    {
        string fullName = FullNameBox.Text.Trim();

        bool isValid = FullNameValidator.Validate(
            fullName,
            out string errorMessage);

        if (isValid)
        {
            ResultText.Text =
                $"Результат проверки:\n" +
                $"ФИО прошло проверку.\n" +
                $"Проверенное ФИО: {fullName}";
        }
        else
        {
            ResultText.Text =
                $"Результат проверки:\n" +
                $"ФИО не прошло проверку.\n" +
                $"Проверенное ФИО: {fullName}\n" +
                $"Причина: {errorMessage}";
        }
    }

    private async Task SendRequestAsync(bool validate)
    {
        string fullName = FullNameBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            ResultText.Text = "Введите ФИО.";
            return;
        }

        if (validate &&
            !FullNameValidator.Validate(fullName, out string errorMessage))
        {
            ResultText.Text = errorMessage;
            return;
        }

        GetDataButton.IsEnabled = false;
        ValidateButton.IsEnabled = false;

        ResultText.Text = "Отправка запроса на сервер...";

        try
        {
            var result = await _apiService.GetFullNameAsync(fullName);

            if (result == null || string.IsNullOrWhiteSpace(result.Value))
            {
                ResultText.Text = "Сервер не вернул данные.";
                return;
            }

            ResultText.Text = validate
                ? $"ФИО прошло проверку. Ответ сервера: {result.Value}"
                : $"Полученные данные: {result.Value}";
        }
        catch (HttpRequestException)
        {
            ResultText.Text =
                "Не удалось подключиться к серверу. " +
                "Проверьте, запущен ли TransferSimulator.";
        }
        catch (TaskCanceledException)
        {
            ResultText.Text = "Время ожидания ответа сервера истекло.";
        }
        catch (Exception ex)
        {
            ResultText.Text = $"Ошибка: {ex.Message}";
        }
        finally
        {
            GetDataButton.IsEnabled = true;
            ValidateButton.IsEnabled = true;
        }
    }
}