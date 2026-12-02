namespace StockQuoteAlert.Domain;

public record AlertDecision(PriceZone Zone, bool Alert);