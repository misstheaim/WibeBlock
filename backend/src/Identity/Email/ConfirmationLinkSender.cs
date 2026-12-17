using System.Text;
using Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;

namespace Identity.Email;

public sealed class ConfirmationLinkSender(UserManager<User> userManager, IEmailSender<User> emailSender, LinkGenerator linkGenerator)
{
    public async Task SendAsync(User user, string email, HttpContext httpContext)
    {
        var token = await userManager.GenerateEmailConfirmationTokenAsync(user);
        var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
        var link = linkGenerator.GetUriByPage(httpContext, "/Account/ConfirmEmail", handler: null, values: new { userId = user.Id, code })
            ?? throw new InvalidOperationException("The /Account/ConfirmEmail page is missing");
        await emailSender.SendConfirmationLinkAsync(user, email, link);
    }
}
