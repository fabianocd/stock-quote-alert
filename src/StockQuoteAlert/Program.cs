using StockQuoteAlert.Cli;

AlertArguments arguments;
try
{
    arguments = AlertArguments.Parse(args);
}
catch (ArgumentException ex)
{
    Console.Error.WriteLine($"Erro: {ex.Message}");
    Console.Error.WriteLine(AlertArguments.Usage);
    return 1;
}

Console.WriteLine(arguments);
return 0;