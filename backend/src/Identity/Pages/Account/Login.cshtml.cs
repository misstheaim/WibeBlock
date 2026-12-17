using System.ComponentModel.DataAnnotations;
using Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Identity.Pages.Account;

public sealed class LoginModel(SignInManager<User> signInManager, UserManager<User> userManager) : PageModel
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

    [BindProperty(SupportsGet = true)]
    public string? ReturnUrl { get; set; }

    public string? SignInError { get; private set; }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var outcome = await signInManager.PasswordSignInAsync(Input.Email, Input.Password, isPersistent: false, lockoutOnFailure: false);

        if (outcome.Succeeded)
            return LocalRedirect(Url.IsLocalUrl(ReturnUrl) ? ReturnUrl : "/");

        if (outcome.IsNotAllowed)
        {
            var user = await userManager.FindByEmailAsync(Input.Email);
            SignInError = user is not null && await userManager.CheckPasswordAsync(user, Input.Password) ?
                "Confirm your email first: open the link we sent you when you signed up." :
                "Wrong email or password.";
        }
        else
        {
            SignInError = "Wrong email or password.";
        }
        return Page();
    }

    public string? AriaHelper(string fieldKey)
    {
        if (ModelState.GetFieldValidationState(fieldKey) is ModelValidationState.Invalid)
            return "true";
        return null;
    }

}