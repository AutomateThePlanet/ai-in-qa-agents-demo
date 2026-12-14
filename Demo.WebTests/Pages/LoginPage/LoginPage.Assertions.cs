using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class LoginPage
{
    public void AssertLoggedIn()
    {
        MyRequestsNavLink.ValidateIsVisible();
    }
}
