using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class LoginPage
{
    // DashboardRedirect.tsx sends a CITIZEN to /dashboard after login (not /citizen/requests).
    private const string CitizenDashboardPath = "/dashboard";

    public void AssertLoggedIn()
    {
        MyRequestsNavLink.ValidateIsVisible();
    }

    // The app stores the JWT it receives at login in localStorage under "accessToken".
    public void AssertJwtTokenStored()
    {
        var token = App.JavaScript.Execute("return window.localStorage.getItem('accessToken');") as string;
        Assert.That(token, Does.Match(@"^[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$"),
            "localStorage 'accessToken' should hold a JWT (header.payload.signature)");
    }

    // A rejected login keeps the user on /login, shows the error alert and stores no JWT.
    public void AssertLoginRejected(string expectedError)
    {
        LoginErrorAlert.ValidateInnerTextIs(expectedError);
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo("/login"),
            "The page shown after a rejected login");
        var token = App.JavaScript.Execute("return window.localStorage.getItem('accessToken');");
        Assert.That(token, Is.Null, "localStorage 'accessToken' should not be set after a rejected login");
    }

    public void AssertRedirectedToCitizenDashboard()
    {
        App.Navigation.WaitForPartialUrl(CitizenDashboardPath);
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(CitizenDashboardPath),
            "The page shown after the citizen logged in");
        LoginButton.ToNotExists().WaitToBe();
    }
}
