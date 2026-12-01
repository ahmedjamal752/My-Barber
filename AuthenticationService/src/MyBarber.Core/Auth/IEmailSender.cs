namespace MyBarber.Core.Auth;

/// <summary>Sends transactional authentication emails.</summary>
public interface IEmailSender
{
    /// <summary>Sends an HTML email.</summary>
    /// <param name="recipient">The destination email address.</param>
    /// <param name="subject">The email subject.</param>
    /// <param name="htmlBody">The HTML email body.</param>
    /// <param name="cancellationToken">A token that can cancel delivery.</param>
    Task SendAsync(string recipient, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
