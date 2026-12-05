namespace StockQuoteAlert.Quotes;

public class BrapiQuoteResponse
{
    public List<BrapiQuoteResult> Results { get; set; } = new();
}

public class BrapiQuoteResult
{
    public decimal RegularMarketPrice { get; set; }
}