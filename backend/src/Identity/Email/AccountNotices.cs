using Identity.Data;

namespace Identity.Email;

internal sealed class AccountNotices(SmtpMailer smtpMailer) : IAccountNotices
{
    public Task SendSignUpAttemptAsync(User user, string email, string loginLink) =>
        smtpMailer.SendTextAsync(email,
            "Someone tried to sign up with your email",
            $"Someone tried to create a WibeBlock account with this email address, but it already has an account.\n\nIf it was you, you can sign in here:\n\n{loginLink}\n\nIf it wasn't you, you can ignore this email. Nothing about your account has changed"
        );

}
