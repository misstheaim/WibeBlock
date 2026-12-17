using Identity.Data;

namespace Identity.Email;

public interface IAccountNotices
{
    Task SendSignUpAttemptAsync(User user, string email, string loginLink);
}
