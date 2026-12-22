using System.Text.RegularExpressions;

namespace PhoneFormatterGUI.Core;

public interface IPhoneNumberFormatter
{
    string Format(string phone);
}

public class PhoneNumberFormatter : IPhoneNumberFormatter
{
    public string Format(string phone)
    {
        if (phone is null) throw new ArgumentNullException(nameof(phone), "phone не может быть None");
        var digits = Regex.Replace(phone, @"\D", "");
        if (digits.Length == 0) throw new ArgumentException("В строке нет цифр");

        if (digits.Length == 11)
        {
            if (digits[0] != '7' && digits[0] != '8')
                throw new ArgumentException("Некорректный код страны");
            digits = "7" + digits.Substring(1);
        }
        else if (digits.Length == 10)
        {
            digits = "7" + digits;
        }
        else
        {
            throw new ArgumentException($"Некорректная длина номера: {digits.Length}");
        }

        return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
    }
}
