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

    [Fact]
    public void EvaluateAboveSemAlerta()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);
        evaluator.Evaluate(22.70m);

        AlertDecision result = evaluator.Evaluate(22.75m);

        Assert.Equal(new AlertDecision(PriceZone.AboveSell, false), result);
    }

    [Fact]
    public void EvaluateDesceESobe()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);
        evaluator.Evaluate(22.70m);
        evaluator.Evaluate(22.63m);

        AlertDecision result = evaluator.Evaluate(22.70m);

        Assert.Equal(new AlertDecision(PriceZone.AboveSell, true), result);
    }

    [Fact]
    public void EvaluateAboveParaBelow()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);
        evaluator.Evaluate(22.70m);

        AlertDecision result = evaluator.Evaluate(22.50m);

        Assert.Equal(new AlertDecision(PriceZone.BelowBuy, true), result);
    }

    [Fact]
    public void EvaluateIgualReferenciaInside()
    {
        AlertEvaluator evaluator = new AlertEvaluator(Sell, Buy);

        AlertDecision atSell = evaluator.Evaluate(22.67m); // igual a Sell 
        AlertDecision atBuy = evaluator.Evaluate(22.59m); // igual a Buy

        Assert.Equal(new AlertDecision(PriceZone.Inside, false), atSell);
        Assert.Equal(new AlertDecision(PriceZone.Inside, false), atBuy);
    }

}