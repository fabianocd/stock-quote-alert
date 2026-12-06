using StockQuoteAlert.Domain;

namespace StockQuoteAlert.Notifications;

public interface AlertNotifier
{
    Task SendAlert(string ticker, decimal price, PriceZone zone, CancellationToken cancellationToken);
}