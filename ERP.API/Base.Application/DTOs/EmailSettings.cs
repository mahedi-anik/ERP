namespace Base.Application.DTOs;

public class EmailSettings
{
    public string Server { get; set; }

    public string From { get; set; }

    public string FromName { get; set; }

    public string OnBehalfOf { get; set; }

    public string OnBehalfOfName { get; set; }

    public int Port { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public bool SSLEnabled { get; set; }
}
