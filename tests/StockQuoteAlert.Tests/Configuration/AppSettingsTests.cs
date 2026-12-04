using StockQuoteAlert.Configuration;

namespace StockQuoteAlert.Tests.Configuration;

public class AppSettingsTests
{
    private static AppSettings ValidSettings()
    {
        return new AppSettings
        {
            Smtp = new SmtpSettings
            {
                Host = "smtp.gmail.com",
                Port = 587,
                Username = "eu@gmail.com",
                Password = "senha-de-app"
            },
            Email = new EmailSettings
            {
                From = "eu@gmail.com",
                To = "destino@exemplo.com"
            },
            Brapi = new BrapiSettings { Token = "token" },
            Monitor = new MonitorSettings { IntervalSeconds = 60 }
        };
    }

    [Fact]
    public void ValidateTudoValido()
    {
        AppSettings settings = ValidSettings();

        List<string> errors = settings.Validate();

        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateSenhaVazia()
    {
        AppSettings settings = ValidSettings();
        settings.Smtp.Password = "";

        List<string> errors = settings.Validate();

        Assert.Equal(new List<string> { "Smtp.Password é obrigatório." }, errors);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(65536)]
    public void ValidatePortaForaDoIntervalo(int port)
    {
        AppSettings settings = ValidSettings();
        settings.Smtp.Port = port;

        List<string> errors = settings.Validate();

        Assert.Equal(new List<string> { "Smtp.Port deve estar entre 1 e 65535." }, errors);
    }

    [Fact]
    public void ValidateEmailInvalido()
    {
        AppSettings settings = ValidSettings();
        settings.Email.To = "abc";

        List<string> errors = settings.Validate();

        Assert.Equal(new List<string> { "Email.To não é um e-mail válido." }, errors);
    }

    [Fact]
    public void ValidateIntervaloMenorQMinimo()
    {
        AppSettings settings = ValidSettings();
        settings.Monitor.IntervalSeconds = 9;

        List<string> errors = settings.Validate();

        Assert.Equal(new List<string> { "Monitor.IntervalSeconds deve ser no mínimo 10." }, errors);
    }

    [Fact]
    public void ValidateIntervaloIgualAoMinimo()
    {
        AppSettings settings = ValidSettings();
        settings.Monitor.IntervalSeconds = 10; // igual ao mínimo

        List<string> errors = settings.Validate();

        Assert.Empty(errors);
    }

    [Fact]
    public void ValidateVariosErros()
    {
        AppSettings settings = ValidSettings();
        settings.Smtp.Host = "";
        settings.Smtp.Password = "";
        settings.Brapi.Token = "";

        List<string> errors = settings.Validate();

        Assert.Equal(3, errors.Count);
    }
}