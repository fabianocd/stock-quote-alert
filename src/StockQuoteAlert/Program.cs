using System.Text.Json;
using StockQuoteAlert.Cli;
using StockQuoteAlert.Configuration;
using StockQuoteAlert.Quotes;
using StockQuoteAlert.Domain;
using StockQuoteAlert.Notifications;
using StockQuoteAlert.Monitoring;

AlertArguments arguments;
try
{
    arguments = AlertArguments.Parse(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Erro: {ex.Message}");
    Console.Error.WriteLine(AlertArguments.Usage);
    return 1;
}

string settingsPath = Path.Combine(AppContext.BaseDirectory, AppSettings.FileName);

AppSettings settings;
try
{
    settings = AppSettings.Load(settingsPath);
}
catch (FileNotFoundException)
{
    Console.Error.WriteLine($"Erro: arquivo de configuração não encontrado: {settingsPath}");
    Console.Error.WriteLine("Copie o appsettings.example.json para appsettings.json e preencha os valores.");
    return 1;
}
catch (JsonException ex)
{
    Console.Error.WriteLine($"Erro: o {AppSettings.FileName} é inválido: {ex.Message}");
    return 1;
}

List<string> errors = settings.Validate();
if (errors.Count > 0)
{
    Console.Error.WriteLine($"Erro: o {AppSettings.FileName} tem problemas:");
    foreach (string error in errors)
        Console.Error.WriteLine($"  - {error}");
    return 1;
}

QuoteProvider quoteProvider = new BrapiQuoteProvider(settings.Brapi.Token);
AlertNotifier notifier = new EmailAlertNotifier(settings.Smtp, settings.Email);
AlertEvaluator evaluator = new AlertEvaluator(arguments.SellPrice, arguments.BuyPrice);
QuoteLoop quoteLoop = new QuoteLoop(quoteProvider, notifier, evaluator, arguments.Ticker, settings.Monitor.IntervalSeconds);

CancellationTokenSource cts = new CancellationTokenSource();
Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

Console.WriteLine($"Monitorando {arguments.Ticker} a cada {settings.Monitor.IntervalSeconds} s " +
    $"(venda acima de {arguments.SellPrice}, compra abaixo de {arguments.BuyPrice}). Ctrl+C para sair.");

try
{
    await quoteLoop.Run(cts.Token);
}
catch (OperationCanceledException)
{
    // Ctrl+C: o encerramento é esperado, não é erro.
}

Console.WriteLine("Monitoramento encerrado.");
return 0;