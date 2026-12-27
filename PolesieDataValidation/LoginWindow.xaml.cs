
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using PolesieDataValidation.Services;

namespace PolesieDataValidation;

public partial class LoginWindow : Window
{
    // Номера фрагментов в текущих позициях.
    // 0 = 1.png, 1 = 2.png, 2 = 3.png, 3 = 4.png.
    private readonly int[] _pieces = { 0, 1, 2, 3 };

    private readonly Random _random = new Random();

    private int _dragStartSlot = -1;

    public string AuthenticatedLogin { get; private set; } = string.Empty;

    public string AuthenticatedRole { get; private set; } = string.Empty;

    public LoginWindow()
    {
        InitializeComponent();

        ShuffleCaptcha();
    }

    // Получение номера позиции по имени элемента.
    private int GetSlotIndex(object sender)
    {
        if (sender is not FrameworkElement element)
            return -1;

        return element.Name switch
        {
            "Slot0" => 0,
            "Slot1" => 1,
            "Slot2" => 2,
            "Slot3" => 3,
            _ => -1
        };
    }

    // Загрузка изображения.
    private BitmapImage LoadImage(int pieceNumber)
    {
        var image = new BitmapImage();

        image.BeginInit();
        image.UriSource = new Uri(
            $"pack://application:,,,/Images/{pieceNumber + 1}.png",
            UriKind.Absolute);
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.EndInit();

        image.Freeze();

        return image;
    }

    // Обновление изображений на экране.
    private void UpdateCaptcha()
    {
        Piece0.Source = LoadImage(_pieces[0]);
        Piece1.Source = LoadImage(_pieces[1]);
        Piece2.Source = LoadImage(_pieces[2]);
        Piece3.Source = LoadImage(_pieces[3]);
    }

    // Случайное перемешивание.
    private void ShuffleCaptcha()
    {
        for (int i = _pieces.Length - 1; i > 0; i--)
        {
            int j = _random.Next(i + 1);

            (_pieces[i], _pieces[j]) = (_pieces[j], _pieces[i]);
        }

        // Не допускаем случайно правильную комбинацию.
        if (IsCaptchaCorrect())
        {
            (_pieces[0], _pieces[1]) = (_pieces[1], _pieces[0]);
        }

        UpdateCaptcha();

        ErrorText.Text = string.Empty;
    }

    // Проверка правильности собранной картинки.
    private bool IsCaptchaCorrect()
    {
        return _pieces.SequenceEqual(new[] { 0, 1, 2, 3 });
    }

    // Запоминаем исходную позицию перетаскивания.
    private void Slot_MouseDown(object sender, MouseButtonEventArgs e)
    {
        _dragStartSlot = GetSlotIndex(sender);
    }

    // Начинаем перетаскивание.
    private void Slot_MouseMove(object sender, MouseEventArgs e)
    {
        if (e.LeftButton != MouseButtonState.Pressed)
            return;

        if (_dragStartSlot < 0)
            return;

        int sourceSlot = _dragStartSlot;

        _dragStartSlot = -1;

        DragDrop.DoDragDrop(
            (DependencyObject)sender,
            sourceSlot,
            DragDropEffects.Move);
    }

    // Разрешаем перемещение фрагментов.
    private void Slot_DragOver(object sender, DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(typeof(int))
            ? DragDropEffects.Move
            : DragDropEffects.None;

        e.Handled = true;
    }

    // Меняем два фрагмента местами.
    private void Slot_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(typeof(int)))
            return;

        int sourceSlot = (int)e.Data.GetData(typeof(int))!;

        int targetSlot = GetSlotIndex(sender);

        if (sourceSlot < 0 || targetSlot < 0)
            return;

        if (sourceSlot == targetSlot)
            return;

        (_pieces[sourceSlot], _pieces[targetSlot]) =
            (_pieces[targetSlot], _pieces[sourceSlot]);

        UpdateCaptcha();

        ErrorText.Text = string.Empty;

        e.Handled = true;
    }

    // Перемешать CAPTCHA повторно.
    private void RefreshCaptcha_Click(object sender, RoutedEventArgs e)
    {
        ShuffleCaptcha();
    }

    // Авторизация.
    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        ErrorText.Text = string.Empty;

        // Сначала проверяем CAPTCHA.
        if (!IsCaptchaCorrect())
        {
            ErrorText.Text =
                "CAPTCHA не пройдена. Соберите изображение правильно.";

            ShuffleCaptcha();

            return;
        }

        // Затем проверяем логин и пароль.
        bool authenticated = AuthenticationService.Authenticate(
            LoginBox.Text.Trim(),
            PasswordBox.Password,
            out string role,
            out string errorMessage);

        if (!authenticated)
        {
            ErrorText.Text = errorMessage;

            ShuffleCaptcha();

            return;
        }

        AuthenticatedLogin = LoginBox.Text.Trim();
        AuthenticatedRole = role;

        DialogResult = true;

        Close();
    }
}
