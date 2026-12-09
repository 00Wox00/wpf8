using System;
using System.Globalization;
using System.Windows.Controls;

namespace WpfApp8.ValidationRules
{
    public class RequiredRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();
            if (input == string.Empty)
            {
                return new ValidationResult(false, "Поле обязательно для заполнения");
            }
            return ValidationResult.ValidResult;
        }
    }

    public class DateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Выберите дату");
            }
            DateTime date = (DateTime)value;
            if (date.Date > DateTime.Today)
            {
                return new ValidationResult(false, "Дата не может быть из будущего");
            }
            return ValidationResult.ValidResult;
        }
    }

    public class MinutesRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();
            int minutes;
            if (!int.TryParse(input, out minutes))
            {
                return new ValidationResult(false, "Необходимо ввести целое число");
            }
            if (minutes <= 0)
            {
                return new ValidationResult(false, "Минут должно быть больше 0");
            }
            return ValidationResult.ValidResult;
        }
    }

    public class LoadRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();
            if (input.Length < 3)
            {
                return new ValidationResult(false, "Минимум 3 символа");
            }
            return ValidationResult.ValidResult;
        }
    }

    public class NoSpacesRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString();

            if (input.Trim() == string.Empty)
            {
                return new ValidationResult(false, "Поле не может быть пустым");
            }
            if (input.Contains(" "))
            {
                return new ValidationResult(false, "Пробелы не допускаются");
            }
            return ValidationResult.ValidResult;
        }
    }
}