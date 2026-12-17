using System.Text;
using Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace Identity.Pages.Account;

public sealed class ConfirmEmailModel(UserManager<User> userManager, SignInManager<User> signInManager) : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string UserId { get; set; } = "";

    [BindProperty(SupportsGet = true)]
    public string Code { get; set; } = "";

    public bool LinkInvalid { get; private set; }

    public bool AlreadyConfirmed { get; private set; }

    private PageResult ShowInvalid()
    {
        LinkInvalid = true;
        return Page();
    }

    public void OnGet()
    {
        if (string.IsNullOrEmpty(Code) || string.IsNullOrEmpty(UserId))
            LinkInvalid = true;
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.FindByIdAsync(UserId);

        if (user is null)
            return ShowInvalid();

        if (user.EmailConfirmed)
        {
            AlreadyConfirmed = true;
            return Page();
        }

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(Code));
        }
        catch (FormatException)
        {
            return ShowInvalid();
        }

        var result = await userManager.ConfirmEmailAsync(user, token);
        if (!result.Succeeded)
            return ShowInvalid();

        await userManager.UpdateSecurityStampAsync(user);
        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToPage("/Index");
    }

}