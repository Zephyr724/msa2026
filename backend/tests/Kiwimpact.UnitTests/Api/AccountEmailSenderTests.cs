using System.Net;
using System.Text.Json;
using Kiwimpact.Api.Security;
using Microsoft.Extensions.Options;

namespace Kiwimpact.UnitTests.Api;

public sealed class AccountEmailSenderTests
{
    [Fact]
    public async Task ResendSenderPostsPlainTextEmailWithBearerAuthentication()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK);
        using var client = new HttpClient(handler)
        {
            BaseAddress = ResendAccountEmailSender.ApiBaseAddress,
        };
        var sender = new ResendAccountEmailSender(
            client,
            Options.Create(EnabledOptions()));

        await sender.SendAsync(
            "member@example.test",
            "Confirm your Kiwimpact email",
            "confirmation body",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("https://api.resend.com/emails", handler.RequestUri?.ToString());
        Assert.Equal("Bearer", handler.AuthorizationScheme);
        Assert.Equal("re_test_api_key", handler.AuthorizationParameter);
        Assert.Equal("Kiwimpact/1.0", handler.UserAgent);

        using var body = JsonDocument.Parse(Assert.IsType<string>(handler.Body));
        Assert.Equal("Kiwimpact <noreply@example.test>", body.RootElement.GetProperty("from").GetString());
        Assert.Equal(
            "member@example.test",
            body.RootElement.GetProperty("to")[0].GetString());
        Assert.Equal(
            "Confirm your Kiwimpact email",
            body.RootElement.GetProperty("subject").GetString());
        Assert.Equal("confirmation body", body.RootElement.GetProperty("text").GetString());
    }

    [Fact]
    public async Task DisabledResendSenderDoesNotCallProvider()
    {
        var handler = new RecordingHandler(HttpStatusCode.OK);
        using var client = new HttpClient(handler)
        {
            BaseAddress = ResendAccountEmailSender.ApiBaseAddress,
        };
        var sender = new ResendAccountEmailSender(
            client,
            Options.Create(new AccountEmailOptions { Enabled = false }));

        await sender.SendAsync(
            "member@example.test",
            "subject",
            "body",
            TestContext.Current.CancellationToken);

        Assert.Equal(0, handler.CallCount);
    }

    [Fact]
    public async Task ResendSenderSurfacesProviderFailureWithoutResponseContent()
    {
        var handler = new RecordingHandler(
            HttpStatusCode.Unauthorized,
            "provider response may contain sensitive diagnostics");
        using var client = new HttpClient(handler)
        {
            BaseAddress = ResendAccountEmailSender.ApiBaseAddress,
        };
        var sender = new ResendAccountEmailSender(
            client,
            Options.Create(EnabledOptions()));

        var exception = await Assert.ThrowsAsync<HttpRequestException>(() =>
            sender.SendAsync(
                "member@example.test",
                "subject",
                "body",
                TestContext.Current.CancellationToken));

        Assert.Equal(HttpStatusCode.Unauthorized, exception.StatusCode);
        Assert.DoesNotContain("sensitive diagnostics", exception.Message, StringComparison.Ordinal);
        Assert.DoesNotContain("re_test_api_key", exception.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("contains whitespace", false)]
    [InlineData("not_a_resend_key", false)]
    [InlineData("re_test_api_key", true)]
    public void ProductionProviderValidationRequiresSingleTokenApiKey(
        string apiKey,
        bool expected)
    {
        var options = EnabledOptions(apiKey);

        Assert.Equal(
            expected,
            AccountEmailOptions.HasValidProductionProvider(options));
    }

    [Theory]
    [InlineData("not-an-address", false)]
    [InlineData("Kiwimpact <noreply@example.test>", true)]
    public void SenderAddressValidationAcceptsMailboxSyntax(string from, bool expected)
    {
        var options = EnabledOptions();
        options = new AccountEmailOptions
        {
            Enabled = options.Enabled,
            From = from,
            Resend = options.Resend,
        };

        Assert.Equal(expected, AccountEmailOptions.HasValidFrom(options));
    }

    [Theory]
    [InlineData("noreply@kiwimpact.local", false)]
    [InlineData("noreply@example.test", false)]
    [InlineData("Kiwimpact <noreply@kiwimpact.nz>", true)]
    public void ProductionSenderRejectsReservedDomains(string from, bool expected)
    {
        var options = new AccountEmailOptions
        {
            Enabled = true,
            From = from,
            Resend = new ResendEmailOptions { ApiKey = "re_test_api_key" },
        };

        Assert.Equal(expected, AccountEmailOptions.HasNonReservedProviderFrom(options));
    }

    private static AccountEmailOptions EnabledOptions(
        string apiKey = "re_test_api_key") => new()
    {
        Enabled = true,
        From = "Kiwimpact <noreply@example.test>",
        Resend = new ResendEmailOptions { ApiKey = apiKey },
    };

    private sealed class RecordingHandler(
        HttpStatusCode statusCode,
        string responseBody = "{}") : HttpMessageHandler
    {
        public int CallCount { get; private set; }
        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? AuthorizationScheme { get; private set; }
        public string? AuthorizationParameter { get; private set; }
        public string? UserAgent { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CallCount++;
            Method = request.Method;
            RequestUri = request.RequestUri;
            AuthorizationScheme = request.Headers.Authorization?.Scheme;
            AuthorizationParameter = request.Headers.Authorization?.Parameter;
            UserAgent = request.Headers.UserAgent.ToString();
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(responseBody),
            };
        }
    }
}
