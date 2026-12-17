using System.ComponentModel.DataAnnotations;
using Identity.Data;
using Identity.Email;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Identity.Pages.Account;

public sealed class ResendConfirmationModel(UserManager<User> userManager, ConfirmationLinkSender linkSender) : PageModel
{
    public sealed class InputModel
    {
        [Required, EmailAddress]
        public string Email { get; set; } = "";
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public bool Sent { get; private set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await userManager.FindByEmailAsync(Input.Email);

        if (user is { EmailConfirmed: false })
            await linkSender.SendAsync(user, Input.Email, HttpContext);

        Sent = true;
        return Page();
    }

    public string? AriaHelper(string fieldKey)
    {
        if (ModelState.GetFieldValidationState(fieldKey) is ModelValidationState.Invalid)
            return "true";
        return null;
    }
}
