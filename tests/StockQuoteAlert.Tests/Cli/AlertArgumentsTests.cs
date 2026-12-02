using StockQuoteAlert.Cli;

namespace StockQuoteAlert.Tests.Cli;

// Testes automatizados

public class AlertArgumentsTests
{
    [Fact]
    public void ParseValoresConvertidos()
    {
        // Entrada
        string[] args = { "PETR4", "22.67", "22.59" };

        // Metodo
        AlertArguments result = AlertArguments.Parse(args);

        // Confere
        Assert.Equal(new AlertArguments("PETR4", 22.67m, 22.59m), result);
    }

    [Theory]
    [InlineData("petr4")]
    [InlineData("Petr4")]
    [InlineData("  PETR4  ")]
    public void ParseTickerMinusculasOuComEspacos(string ticker)
    {
        AlertArguments result = AlertArguments.Parse(new[] { ticker, "22.67", "22.59" });

        Assert.Equal("PETR4", result.Ticker);
    }

    [Fact]
    public void ParsePrecoInteiro()
    {
        AlertArguments result = AlertArguments.Parse(new[] { "PETR4", "23", "22" });

        Assert.Equal(new AlertArguments("PETR4", 23m, 22m), result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public void Parse_QuantidadeErradaDeArgumentos_LancaExcecao(int count)
    {
        string[] args = Enumerable.Repeat("10", count).ToArray();

        Assert.Throws<ArgumentException>(() => AlertArguments.Parse(args));
    }


    
}