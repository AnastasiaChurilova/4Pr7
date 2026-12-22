using System.Text.RegularExpressions;

namespace PhoneIntegration.Core;

public class PhoneNumberFormatterGen3 : IPhoneNumberFormatter
{
    public string Format(string phone)
    {
        if (phone is null) throw new ArgumentNullException(nameof(phone));
        var digits = Regex.Replace(phone, @"\D", "");
        if (digits.Length == 0) throw new ArgumentException("Во входной строке нет ни одной цифры");

        if (digits.Length == 11)
        {
            if (digits[0] == '8' || digits[0] == '7')
                digits = "7" + digits.Substring(1);
            else
                throw new ArgumentException($"11-значный номер должен начинаться с '7' или '8', получено: '{digits[0]}'");
        }
        else if (digits.Length == 10)
        {
            digits = "7" + digits;
        }
        else
        {
            throw new ArgumentException($"Ожидалось 10 или 11 цифр, получено: {digits.Length}");
        }

        return $"+{digits[0]} ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
    }
}
