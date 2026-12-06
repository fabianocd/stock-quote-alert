using System.Globalization;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using StockQuoteAlert.Configuration;
using StockQuoteAlert.Domain;

namespace StockQuoteAlert.Notifications;

public class EmailAlertNotifier : AlertNotifier
{
    private SmtpSettings _smtp;
    private EmailSettings _email;

    public EmailAlertNotifier(SmtpSettings smtp, EmailSettings email)
    {
        _smtp = smtp;
        _email = email;
    }

    public async Task SendAlert(string ticker, decimal price, PriceZone zone, CancellationToken cancellationToken)
    {
        string action;
        if (zone == PriceZone.AboveSell)
            action = "VENDER";
        else if (zone == PriceZone.BelowBuy)
            action = "COMPRAR";
        else
            throw new ArgumentException($"Não há alerta para a zona {zone}.");

        string formattedPrice = price.ToString("C", new CultureInfo("pt-BR"));

        MimeMessage message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(_email.From));
        message.To.Add(MailboxAddress.Parse(_email.To));
        message.Subject = $"{ticker}: aconselho {action}";
        message.Body = new TextPart("plain")
        {
            Text = $"O ativo {ticker} está cotado a {formattedPrice}.\nAconselho {action}."
        };

        using SmtpClient client = new SmtpClient();
        await client.ConnectAsync(_smtp.Host, _smtp.Port, SecureSocketOptions.Auto, cancellationToken);
        await client.AuthenticateAsync(_smtp.Username, _smtp.Password, cancellationToken);
        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}