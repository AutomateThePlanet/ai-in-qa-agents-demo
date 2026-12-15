using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class LoginPage
{
    public Email EmailInput =>
        App.Components.CreateByCss<Email>("[data-testid='cs-login-email'] input");

    public Password PasswordInput =>
        App.Components.CreateByCss<Password>("[data-testid='cs-login-password'] input");

    public Button LoginButton =>
        App.Components.CreateByCss<Button>("[data-testid='cs-login-submit']");

    // MUI error alert shown above the form when the login is rejected.
    public Div LoginErrorAlert =>
        App.Components.CreateByCss<Div>("[data-testid='cs-login-error']");

    // Rendered in the app bar only after a successful login.
    public Anchor MyRequestsNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-my-requests']");
}
