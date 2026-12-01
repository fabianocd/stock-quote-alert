using System.Globalization;

namespace StockQuoteAlert.Cli;

public record AlertArguments(string Ticker, decimal SellPrice, decimal BuyPrice)
{
    public const string Usage =
        "Uso: stock-quote-alert <ATIVO> <PRECO_VENDA> <PRECO_COMPRA>\n" +
        "Exemplo: stock-quote-alert PETR4 22.67 22.59";

    public static AlertArguments Parse(string[] args)
    {
        if (args.Length != 3)
            throw new ArgumentException($"Esperados 3 argumentos, mas foram recebidos {args.Length}.");

        string ticker = args[0].Trim().ToUpperInvariant();
        if (ticker.Length == 0)
            throw new ArgumentException("O ativo não pode ser vazio.");

        decimal sellPrice = ParsePrice(args[1], "preço de venda");
        decimal buyPrice = ParsePrice(args[2], "preço de compra");
        
        if (sellPrice <= buyPrice)
            throw new ArgumentException(
                $"O preço de venda ({args[1]}) deve ser maior que o de compra ({args[2]}).");

        return new AlertArguments(ticker, sellPrice, buyPrice);
    }

    private static decimal ParsePrice(string text, string name)
    {
        NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;

        bool ok = decimal.TryParse(text.Trim(), style, CultureInfo.InvariantCulture, out decimal price);
        if (!ok)
            throw new ArgumentException(
                $"O {name} \"{text}\" não é um número válido. Use ponto como separador decimal (ex.: 22.67).");

        if (price <= 0)
            throw new ArgumentException($"O {name} deve ser maior que zero.");

        return price;
    }

}