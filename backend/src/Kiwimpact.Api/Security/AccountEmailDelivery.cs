using System.Text;
using System.Threading.Channels;
using Kiwimpact.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace Kiwimpact.Api.Security;

public enum AccountEmailWorkType
{
    Confirmation,
    PasswordReset,
}

public sealed record AccountEmailWorkItem(
    AccountEmailWorkType Type,
    string Email);

public interface IAccountEmailWorkQueue
{
    void Enqueue(AccountEmailWorkItem item);
}

public sealed class AccountEmailWorkQueue(
    ILogger<AccountEmailWorkQueue> logger) : IAccountEmailWorkQueue
{
    private const int Capacity = 256;
    private readonly Channel<AccountEmailWorkItem> _channel =
        Channel.CreateBounded<AccountEmailWorkItem>(new BoundedChannelOptions(Capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = true,
            SingleWriter = false,
        });

    public void Enqueue(AccountEmailWorkItem item)
    {
        if (!_channel.Writer.TryWrite(item))
        {
            logger.LogWarning(
                "Account email work queue is full; dropped {WorkType} request.",
                item.Type);
        }
    }

    internal IAsyncEnumerable<AccountEmailWorkItem> ReadAllAsync(
        CancellationToken ct) => _channel.Reader.ReadAllAsync(ct);
}

public sealed class AccountEmailDeliveryService(
    UserManager<ApplicationUser> userManager,
    IAccountEmailSender emailSender,
    IConfiguration configuration,
    ILogger<AccountEmailDeliveryService> logger)
{
    public async Task ProcessAsync(AccountEmailWorkItem item, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(item.Email);
        if (user is null)
            return;

        switch (item.Type)
        {
            case AccountEmailWorkType.Confirmation:
                if (!await userManager.IsEmailConfirmedAsync(user))
                    await SendConfirmationAsync(user, ct);
                break;
            case AccountEmailWorkType.PasswordReset:
                if (await userManager.IsEmailConfirmedAsync(user))
                    await SendPasswordResetAsync(user, ct);
                break;
            default:
                throw new InvalidOperationException("Unsupported account email work type.");
        }
    }

    public async Task SendConfirmationAsync(ApplicationUser user, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return;

        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var url = BuildFrontendUrl(
            "/confirm-email",
            ("userId", user.Id.ToString()),
            ("token", encoded));
        await SendAsync(
            user,
            "Confirm your Kiwimpact email",
            $"Confirm your email within 24 hours:\n{url}",
            "Confirmation",
            ct);
    }

    private async Task SendPasswordResetAsync(ApplicationUser user, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
            return;

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var encoded = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var url = BuildFrontendUrl(
            "/reset-password",
            ("email", user.Email),
            ("token", encoded));
        await SendAsync(
            user,
            "Reset your Kiwimpact password",
            $"Reset your password within 45 minutes:\n{url}",
            "Password reset",
            ct);
    }

    private async Task SendAsync(
        ApplicationUser user,
        string subject,
        string textBody,
        string operation,
        CancellationToken ct)
    {
        try
        {
            await emailSender.SendAsync(user.Email!, subject, textBody, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            // Provider diagnostics, request bodies, and credentials are not
            // written to Kiwimpact application logs.
            logger.LogError(
                exception,
                "{Operation} email delivery failed for account {UserId}.",
                operation,
                user.Id);
        }
    }

    private string BuildFrontendUrl(
        string path,
        params (string Key, string Value)[] query)
    {
        var root = (configuration["Auth:FrontendBaseUrl"] ?? "http://localhost:5173")
            .TrimEnd('/');
        return FrontendAccountLinkBuilder.Build(root, path, query);
    }
}

public sealed class AccountEmailDeliveryHostedService(
    AccountEmailWorkQueue queue,
    IServiceScopeFactory scopeFactory,
    ILogger<AccountEmailDeliveryHostedService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await foreach (var item in queue.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await using var scope = scopeFactory.CreateAsyncScope();
                    var delivery = scope.ServiceProvider
                        .GetRequiredService<AccountEmailDeliveryService>();
                    await delivery.ProcessAsync(item, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    return;
                }
                catch (Exception exception)
                {
                    logger.LogError(
                        exception,
                        "Account email background processing failed for {WorkType}.",
                        item.Type);
                }
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            // Normal host shutdown.
        }
    }
}
