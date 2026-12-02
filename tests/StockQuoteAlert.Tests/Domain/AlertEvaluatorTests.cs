using StockQuoteAlert.Domain;

namespace StockQuoteAlert.Tests.Domain;

public class AlertEvaluatorTests
{
    private const decimal Sell = 22.67m;
    private const decimal Buy = 22.59m;

    [Fact]
    public void EvaluateInside()
    {
        // Entrada
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);

        // Metodo
        AlertDecision result = evaluator.Evaluate(22.63m);

        // Confere
        Assert.Equal(new AlertDecision(PriceZone.Inside, false), result);
    }

    [Fact]
    public void EvaluateAboveVender()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);

        AlertDecision result = evaluator.Evaluate(22.70m);

        Assert.Equal(new AlertDecision(PriceZone.AboveSell, true), result);
    }

    [Fact]
    public void EvaluateBelowComprar()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);

        AlertDecision result = evaluator.Evaluate(22.50m);

        Assert.Equal(new AlertDecision(PriceZone.BelowBuy, true), result);
    }
}