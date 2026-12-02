namespace StockQuoteAlert.Domain;

public class AlertEvaluator
{
    private readonly decimal _sellPrice;
    private readonly decimal _buyPrice;
    private PriceZone _currentZone = PriceZone.Inside;

    public AlertEvaluator(decimal sellPrice, decimal buyPrice)
    {
        _sellPrice = sellPrice;
        _buyPrice = buyPrice;
    }

    public AlertDecision Evaluate(decimal price)
    {
        PriceZone newZone = GetZone(price);

        bool alert = newZone != PriceZone.Inside && newZone != _currentZone;

        _currentZone = newZone;

        return new AlertDecision(newZone, alert);
    }

    private PriceZone GetZone(decimal price)
    {
        if (price > _sellPrice)
            return PriceZone.AboveSell;

        if (price < _buyPrice)
            return PriceZone.BelowBuy;

        return PriceZone.Inside;
    }

}