namespace StockQuoteAlert.Quotes;

public interface QuoteProvider
{
    Task<decimal> GetPrice(string ticker, CancellationToken cancellationToken);
}