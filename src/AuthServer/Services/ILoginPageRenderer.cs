namespace AuthServer.Services;

public interface ILoginPageRenderer
{
    string Render(string returnUrl);
}
