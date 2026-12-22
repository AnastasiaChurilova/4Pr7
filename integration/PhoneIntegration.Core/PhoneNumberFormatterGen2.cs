using System.Text.RegularExpressions;

namespace PhoneIntegration.Core;

public class PhoneNumberFormatterGen2 : IPhoneNumberFormatter
{
    public string Format(string phone)
    {
        if (phone is null) throw new ArgumentNullException(nameof(phone));
        var digits = Regex.Replace(phone, @"\D", "");
        if (digits.Length == 0) throw new ArgumentException("Нет цифр в номере");

        if (digits.Length == 11 && (digits[0] == '7' || digits[0] == '8'))
            digits = "7" + digits.Substring(1);
        if (digits.Length == 10)
            digits = "7" + digits;
        if (digits.Length != 11)
            throw new ArgumentException("Неверная длина");

        return $"+7 ({digits.Substring(1, 3)}) {digits.Substring(4, 3)}-{digits.Substring(7, 2)}-{digits.Substring(9, 2)}";
    }
}
