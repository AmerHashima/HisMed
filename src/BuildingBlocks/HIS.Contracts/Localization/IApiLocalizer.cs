namespace HIS.Contracts.Localization;

public interface IApiLocalizer
{
    string this[string key] { get; }
    string Language { get; }
    string Direction { get; }
}
