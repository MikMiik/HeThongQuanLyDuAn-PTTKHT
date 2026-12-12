namespace QldaApi.Application.Common;

/// <summary>
/// Sinh ma tu dong theo BR-12: TIEN_TO-STT hoac TIEN_TO-NAM-STT.
/// </summary>
public static class CodeGenerator
{
    public static string NextCode(string prefix, string? lastCode, int digits = 3)
    {
        var nextNumber = ExtractTrailingNumber(lastCode) + 1;
        return $"{prefix}-{nextNumber.ToString().PadLeft(digits, '0')}";
    }

    public static string NextYearlyCode(string prefix, int year, string? lastCode, int digits = 3)
    {
        var nextNumber = ExtractTrailingNumber(lastCode) + 1;
        return $"{prefix}-{year}-{nextNumber.ToString().PadLeft(digits, '0')}";
    }

    private static int ExtractTrailingNumber(string? code)
    {
        if (string.IsNullOrWhiteSpace(code)) return 0;
        var lastDash = code.LastIndexOf('-');
        if (lastDash < 0 || lastDash == code.Length - 1) return 0;
        return int.TryParse(code[(lastDash + 1)..], out var number) ? number : 0;
    }
}
