using NUnit.Framework;
using PhoneIntegration.Core;
using PhoneIntegration.Core.Services;
using System.Collections.Generic;

namespace PhoneIntegration.Tests;

[TestFixture]
public class PhoneIntegrationTests
{
    private static IEnumerable<TestCaseData> GetImplementations()
    {
        yield return new TestCaseData(new PhoneNumberFormatterGen1()).SetName("Gen1_Qwen");
        yield return new TestCaseData(new PhoneNumberFormatterGen2()).SetName("Gen2_GigaChat");
        yield return new TestCaseData(new PhoneNumberFormatterGen3()).SetName("Gen3_DeepSeek");
    }

    // 1. Валидные данные
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_ValidPhone_ReturnsFormatted(IPhoneNumberFormatter formatter)
    {
        var service = new PhoneReportService(formatter);
        var report = service.BuildReport(new[] { "8 912 345 67 89", "9123456789" });
        Assert.That(report, Is.EqualTo("Отчёт: всего 2, успешно 2, ошибок 0."));
    }

    // 2. Невалидные данные
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_InvalidPhone_ThrowsArgumentException(IPhoneNumberFormatter formatter)
    {
        Assert.Throws<ArgumentException>(() => formatter.Format("123"));
    }

    // 3. Побочные эффекты / состояние (последовательные вызовы)
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_SequentialCalls_StateIsolation(IPhoneNumberFormatter formatter)
    {
        var a = formatter.Format("8 912 345 67 89");
        var b = formatter.Format("9123456789");
        Assert.That(a, Is.EqualTo(b));
    }

    // 4. Граничные условия: пустой список
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_EmptyList_ReturnsEmptyMessage(IPhoneNumberFormatter formatter)
    {
        var service = new PhoneReportService(formatter);
        var report = service.BuildReport(new List<string>());
        Assert.That(report, Is.EqualTo("Список номеров пуст."));
    }

    // 5. Изоляция: свежий экземпляр на каждый тест
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_FreshInstance_DoesNotAffectOtherTests(IPhoneNumberFormatter formatter)
    {
        var service = new PhoneReportService(formatter);
        Assert.That(service.BuildReport(new[] { "8 (912) 345-67-89" }),
            Is.EqualTo("Отчёт: всего 1, успешно 1, ошибок 0."));
    }

    // 6. Контракт при 11-значном с кодом страны не 7/8
    [TestCaseSource(nameof(GetImplementations))]
    public void Integration_CountryCodeInvalid_Behaviour(IPhoneNumberFormatter formatter)
    {
        // Gen1 и Gen3 выбрасывают исключение, Gen2 — нет (дефект)
        if (formatter is PhoneNumberFormatterGen2)
        {
            Assert.DoesNotThrow(() => formatter.Format("1 999 123 45 67"));
        }
        else
        {
            Assert.Throws<ArgumentException>(() => formatter.Format("1 999 123 45 67"));
        }
    }
}
