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
    public void ParseQuantidadeErradaDeArgumentosExcecao(int count)
    {
        string[] args = Enumerable.Repeat("10", count).ToArray();

        Assert.Throws<ArgumentException>(() => AlertArguments.Parse(args));
    }

    [Theory]
    [InlineData("abc")]
    [InlineData("")]
    [InlineData("22,67")]  
    [InlineData("R$22.67")]
    public void ParsePrecoDeVendaExcecao(string sellPrice)
    {
        var ex = Assert.Throws<ArgumentException>(
            () => AlertArguments.Parse(new[] { "PETR4", sellPrice, "22.59" }));

        Assert.Contains("preço de venda", ex.Message);
        Assert.Contains("não é um número válido", ex.Message);
    }

    [Fact]
    public void ParsePrecoDeCompraExcecao()
    {
        var ex = Assert.Throws<ArgumentException>(
            () => AlertArguments.Parse(new[] { "PETR4", "22.67", "22,59" }));

        Assert.Contains("preço de compra", ex.Message);
    }

    [Theory]
    [InlineData("22.59", "22.67")]
    [InlineData("22.67", "22.67")]
    public void ParseVendaMenorQCompraExcecao(string sellText, string buyText)
    {
        var ex = Assert.Throws<ArgumentException>(
            () => AlertArguments.Parse(new[] { "PETR4", sellText, buyText }));

        Assert.Contains("maior que o de compra", ex.Message);
    }
    
}