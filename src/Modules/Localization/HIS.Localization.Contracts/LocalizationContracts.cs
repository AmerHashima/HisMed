namespace HIS.Localization.Contracts;

public sealed record SupportedLanguage(string Code, string Name, string NativeName, string Direction);
public sealed record LocalizationUsage(string Header, string QueryString, string Cookie);
public sealed record LocalizationConfiguration(
    string CurrentLanguage,
    string Direction,
    IReadOnlyCollection<SupportedLanguage> SupportedLanguages,
    LocalizationUsage Usage);
public sealed record LanguageSelection(string Language, string Direction);
