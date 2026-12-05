using System.Net.Http.Headers;
using System.Text.Json;

namespace StockQuoteAlert.Quotes;

public class BrapiQuoteProvider : QuoteProvider
{
    private const string BaseUrl = "https://brapi.dev/api/quote/";

    private static JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private HttpClient _httpClient;

    public BrapiQuoteProvider(string token)
    {
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(10) };
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<decimal> GetPrice(string ticker, CancellationToken cancellationToken)
    {
        string url = BaseUrl + ticker;

        HttpResponseMessage response = await _httpClient.GetAsync(url, cancellationToken);

        if (!response.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"A brapi respondeu {(int)response.StatusCode} ({response.ReasonPhrase}) para {ticker}.");

        string json = await response.Content.ReadAsStringAsync(cancellationToken);
        BrapiQuoteResponse quote = JsonSerializer.Deserialize<BrapiQuoteResponse>(json, JsonOptions)
            ?? throw new InvalidOperationException($"A brapi devolveu uma resposta vazia para {ticker}.");

        if (quote.Results.Count == 0)
            throw new InvalidOperationException($"A brapi não encontrou o ativo {ticker}.");

        decimal price = quote.Results[0].RegularMarketPrice;
        if (price <= 0)
            throw new InvalidOperationException($"A brapi não devolveu um preço válido para {ticker}.");

        return price;
    }
}