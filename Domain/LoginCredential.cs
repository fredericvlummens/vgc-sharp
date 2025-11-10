namespace Domain;

public class LoginCredential(string username, string password)
{
    public string Username => username;
    public string Password => password; // make sure pwd is hashed!
}