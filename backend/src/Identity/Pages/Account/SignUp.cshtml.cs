using System.ComponentModel.DataAnnotations;
using Identity.Data;
using Identity.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace Identity.Pages.Account;

public sealed class SignUpModel(
    IOptions<IdentityOptions> identityOptions,
    UserManager<User> userManager,
    ConfirmationLinkSender linkSender,
    IAccountNotices notices) : PageModel
{
    public sealed class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";

        [Required, DataType(DataType.Password)]
        public string Password { get; set; } = "";
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public PasswordOptions PasswordOptions { get; } = identityOptions.Value.Password;

    public IReadOnlyList<string> PasswordRules { get; } = BuildRules(identityOptions.Value.Password);

    private static IReadOnlyList<string> BuildRules(PasswordOptions options)
    {
        var rules = new List<string> { $"At least {options.RequiredLength} characters." };
        return rules;
    }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = new User { UserName = Input.Email, Email = Input.Email };
        var result = await userManager.CreateAsync(user, Input.Password);

        if (result.Succeeded)
        {
            await linkSender.SendAsync(user, Input.Email, HttpContext);
            return RedirectToPage("./CheckEmail");
        }

        if (result.Errors.Any(error => error.Code is nameof(IdentityErrorDescriber.DuplicateEmail) or nameof(IdentityErrorDescriber.DuplicateUserName)))
        {
            var account = await userManager.FindByEmailAsync(Input.Email);
            if (account is { EmailConfirmed: true })
                await notices.SendSignUpAttemptAsync(account, Input.Email, LoginLink());
            else if (account is not null)
            {
                var resetToken = await userManager.GeneratePasswordResetTokenAsync(account);
                var resetOutcome = await userManager.ResetPasswordAsync(account, resetToken, Input.Password);
                if (!resetOutcome.Succeeded)
                    throw new InvalidOperationException("Resetting the password failed: " + string.Join(" ", resetOutcome.Errors.Select(error => error.Description)));
                await linkSender.SendAsync(account, Input.Email, HttpContext);
            }
            return RedirectToPage("./CheckEmail");
        }

        foreach (var error in result.Errors)
            ModelState.AddModelError(KeyFor(error), MessageFor(error));

        return Page();
    }

    private static string KeyFor(IdentityError error) =>
        error.Code.StartsWith("Password", StringComparison.Ordinal) ? "Input.Password" : "Input.Email";

    private static string MessageFor(IdentityError error) =>
        error.Code is nameof(IdentityErrorDescriber.InvalidUserName) ? "This email address can't be used." : error.Description;

    public string? AriaHelper(string fieldKey)
    {
        if (ModelState.GetFieldValidationState(fieldKey) is ModelValidationState.Invalid)
            return "true";
        return null;
    }

    private string LoginLink() =>
        Url.Page("/Account/Login", pageHandler: null, values: null, protocol: Request.Scheme)
            ?? throw new InvalidOperationException("The /Account/Login page is missing");
}
