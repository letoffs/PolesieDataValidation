using System.Text.RegularExpressions;

namespace PolesieDataValidation.Services;

public static class FullNameValidator
{
    private static readonly Regex FullNameRegex = new(
        @"^[А-Яа-яЁёA-Za-z]+(?:-[А-Яа-яЁёA-Za-z]+)?\s+[А-Яа-яЁёA-Za-z]+(?:-[А-Яа-яЁёA-Za-z]+)?\s+[А-Яа-яЁёA-Za-z]+(?:-[А-Яа-яЁёA-Za-z]+)?$",
        RegexOptions.Compiled);

    public static bool Validate(string fullName, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(fullName))
        {
            errorMessage = "Введите ФИО.";
            return false;
        }

        fullName = fullName.Trim();

        if (fullName.Length < 5 || fullName.Length > 150)
        {
            errorMessage = "ФИО должно содержать от 5 до 150 символов.";
            return false;
        }

        if (!FullNameRegex.IsMatch(fullName))
        {
            errorMessage =
                "Некорректное ФИО. Введите фамилию, имя и отчество. " +
                "Допускаются только буквы, пробелы и дефис.";

            return false;
        }

        return true;
    }
}