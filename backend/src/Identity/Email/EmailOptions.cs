namespace Identity.Email;

internal sealed class EmailOptions
{
    public string SmtpHost { get; set; } = "";
    public int SmtpPort { get; set; }
    public string FromName { get; set; } = "";
    public string FromAddress { get; set; } = "";
}
