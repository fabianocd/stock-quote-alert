using StockQuoteAlert.Domain;
using StockQuoteAlert.Notifications;
using StockQuoteAlert.Quotes;

namespace StockQuoteAlert.Monitoring;

public class QuoteLoop
{
    private QuoteProvider _quoteProvider;
    private AlertNotifier _notifier;
    private AlertEvaluator _evaluator;
    private string _ticker;
    private int _intervalSeconds;

    public QuoteLoop(QuoteProvider quoteProvider, AlertNotifier notifier, AlertEvaluator evaluator,
        string ticker, int intervalSeconds)
    {
        _quoteProvider = quoteProvider;
        _notifier = notifier;
        _evaluator = evaluator;
        _ticker = ticker;
        _intervalSeconds = intervalSeconds;
    }

    public async Task Run(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                decimal price = await _quoteProvider.GetPrice(_ticker, cancellationToken);
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {_ticker}: {price}");

                AlertDecision decision = _evaluator.Evaluate(price);
                if (decision.Alert)
                {
                    await _notifier.SendAlert(_ticker, price, decision.Zone, cancellationToken);
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] E-mail de alerta enviado ({decision.Zone}).");
                }
            }
            catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
            {
                Console.Error.WriteLine($"[{DateTime.Now:HH:mm:ss}] Erro: {ex.Message}");
            }

            await Task.Delay(TimeSpan.FromSeconds(_intervalSeconds), cancellationToken);
        }
    }
}