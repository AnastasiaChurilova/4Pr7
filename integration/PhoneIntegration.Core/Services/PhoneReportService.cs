namespace PhoneIntegration.Core.Services;

public class PhoneReportService
{
    private readonly IPhoneNumberFormatter _formatter;

    public PhoneReportService(IPhoneNumberFormatter formatter)
        => _formatter = formatter;

    public string BuildReport(IEnumerable<string> phones)
    {
        var list = phones.ToList();
        if (list.Count == 0) return "Список номеров пуст.";

        var success = 0;
        var errors = 0;
        foreach (var p in list)
        {
            try
            {
                _formatter.Format(p);
                success++;
            }
            catch (ArgumentException)
            {
                errors++;
            }
        }

        return $"Отчёт: всего {list.Count}, успешно {success}, ошибок {errors}.";
    }
}
