using Identity.Data;
using Microsoft.AspNetCore.Identity;

namespace Identity.Email;

internal sealed class AccountEmailSender(SmtpMailer smtpMailer) : IEmailSender<User>
{

    public Task SendConfirmationLinkAsync(User user, string email, string confirmationLink) =>
        smtpMailer.SendTextAsync(email,
            "Confirm your email for WibeBlock",
            $"Welcome to WibeBlock!\n\nOpen this link to confirm your email address and sign in:\n\n{confirmationLink}\n\nIf you didn't create a WibeBlock account, you can ignore this email."
        );

    public Task SendPasswordResetLinkAsync(User user, string email, string resetLink) =>
        smtpMailer.SendTextAsync(email,
            "Reset your WibeBlock password",
            $"Someone asked to reset the password of your WibeBlock account.\n\nOpen this link to choose a new password:\n\n{resetLink}\n\nIf it wasn't you, you can ignore this email. Your password stays the same."
        );

    public Task SendPasswordResetCodeAsync(User user, string email, string resetCode) =>
        smtpMailer.SendTextAsync(email,
            "Your WibeBlock password reset code",
            $"Someone asked to reset the password of your WibeBlock account.\n\nYour reset code is:\n\n{resetCode}\n\nIf it wasn't you, you can ignore this email. Your password stays the same."
        );

}
