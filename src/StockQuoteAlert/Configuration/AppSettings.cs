using System.Net.Mail;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace StockQuoteAlert.Configuration;

public class AppSettings
{
    public const string FileName = "appsettings.json";
    public const int MinIntervalSeconds = 10;

    public SmtpSettings Smtp { get; set; } = new();
    public EmailSettings Email { get; set; } = new();
    public BrapiSettings Brapi { get; set; } = new();
    public MonitorSettings Monitor { get; set; } = new();

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    public static AppSettings Load(string path)
    {
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<AppSettings>(json, JsonOptions)
            ?? throw new JsonException("O arquivo está vazio (null).");
    }

    public List<string> Validate()
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(Smtp.Host))
            errors.Add("Smtp.Host é obrigatório.");
        if (Smtp.Port < 1 || Smtp.Port > 65535)
            errors.Add("Smtp.Port deve estar entre 1 e 65535.");
        if (string.IsNullOrWhiteSpace(Smtp.Username))
            errors.Add("Smtp.Username é obrigatório.");
        if (string.IsNullOrWhiteSpace(Smtp.Password))
            errors.Add("Smtp.Password é obrigatório.");

        if (!MailAddress.TryCreate(Email.From, out _))
            errors.Add("Email.From não é um e-mail válido.");
        if (!MailAddress.TryCreate(Email.To, out _))
            errors.Add("Email.To não é um e-mail válido.");

        if (string.IsNullOrWhiteSpace(Brapi.Token))
            errors.Add("Brapi.Token é obrigatório.");

        if (Monitor.IntervalSeconds < MinIntervalSeconds)
            errors.Add($"Monitor.IntervalSeconds deve ser no mínimo {MinIntervalSeconds}.");

        return errors;
    }
}