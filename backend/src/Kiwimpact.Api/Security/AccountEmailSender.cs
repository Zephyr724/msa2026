using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.Mail;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

namespace Kiwimpact.Api.Security;

public interface IAccountEmailSender
{
    Task SendAsync(string recipient, string subject, string textBody, CancellationToken ct);
}

public sealed class AccountEmailOptions
{
    public const string SectionName = "Email";

    public bool Enabled { get; init; }
    public string From { get; init; } = string.Empty;
    public SmtpEmailOptions Smtp { get; init; } = new();
    public ResendEmailOptions Resend { get; init; } = new();

    public static bool HasValidFrom(AccountEmailOptions options) =>
        !options.Enabled || MailAddress.TryCreate(options.From, out _);

    public static bool HasValidDevelopmentProvider(AccountEmailOptions options) =>
        !options.Enabled ||
        (!string.IsNullOrWhiteSpace(options.Smtp.Host) &&
         options.Smtp.Port is > 0 and <= 65535);

    public static bool HasValidProductionProvider(AccountEmailOptions options) =>
        !options.Enabled ||
        (options.Resend.ApiKey.StartsWith("re_", StringComparison.Ordinal) &&
         options.Resend.ApiKey.Length > 3 &&
         !options.Resend.ApiKey.Any(char.IsWhiteSpace));

    public static bool HasNonReservedProviderFrom(AccountEmailOptions options)
    {
        if (!options.Enabled)
            return true;
        if (!MailAddress.TryCreate(options.From, out var address))
            return false;

        var host = address.Host;
        return !host.EndsWith(".local", StringComparison.OrdinalIgnoreCase) &&
               !host.EndsWith(".test", StringComparison.OrdinalIgnoreCase) &&
               !host.EndsWith(".invalid", StringComparison.OrdinalIgnoreCase) &&
               !host.EndsWith(".example", StringComparison.OrdinalIgnoreCase);
    }
}

public sealed class SmtpEmailOptions
{
    public string Host { get; init; } = "localhost";
    public int Port { get; init; } = 1025;
}

public sealed class ResendEmailOptions
{
    public string ApiKey { get; init; } = string.Empty;
}

public sealed class SmtpAccountEmailSender(
    IOptions<AccountEmailOptions> options) : IAccountEmailSender
{
    public async Task SendAsync(
        string recipient, string subject, string textBody, CancellationToken ct)
    {
        var email = options.Value;
        if (!email.Enabled)
            return;

        using var message = new MailMessage(email.From, recipient, subject, textBody);
        using var client = new SmtpClient(email.Smtp.Host, email.Smtp.Port)
        {
            EnableSsl = false,
            UseDefaultCredentials = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
        };
        ct.ThrowIfCancellationRequested();
        await client.SendMailAsync(message, ct);
    }
}

public sealed class ResendAccountEmailSender(
    HttpClient client,
    IOptions<AccountEmailOptions> options) : IAccountEmailSender
{
    internal static readonly Uri ApiBaseAddress = new("https://api.resend.com/");

    public async Task SendAsync(
        string recipient, string subject, string textBody, CancellationToken ct)
    {
        var email = options.Value;
        if (!email.Enabled)
            return;

        using var request = new HttpRequestMessage(HttpMethod.Post, "emails")
        {
            Content = JsonContent.Create(new ResendEmailRequest(
                email.From,
                [recipient],
                subject,
                textBody)),
        };
        request.Headers.Authorization = new AuthenticationHeaderValue(
            "Bearer",
            email.Resend.ApiKey);
        request.Headers.UserAgent.ParseAdd("Kiwimpact/1.0");

        using var response = await client.SendAsync(request, ct);
        if (response.StatusCode is HttpStatusCode.OK or HttpStatusCode.Created)
            return;

        throw new HttpRequestException(
            $"Resend rejected the account email with HTTP {(int)response.StatusCode}.",
            inner: null,
            response.StatusCode);
    }

    private sealed record ResendEmailRequest(
        [property: JsonPropertyName("from")] string From,
        [property: JsonPropertyName("to")] string[] To,
        [property: JsonPropertyName("subject")] string Subject,
        [property: JsonPropertyName("text")] string Text);
}
