using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class LoginPage : WebPage
{
    public override string Url => "http://localhost:5173/login";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
    }

    // Citizen login: waits for the citizen-only "My Requests" link.
    public void Login(string email, string password)
    {
        SubmitCredentials(email, password);
        MyRequestsNavLink.ToExists().WaitToBe();
    }

    // Fills and submits the form without waiting for a role-specific page; the caller waits for its landing page.
    public void SubmitCredentials(string email, string password)
    {
        EmailInput.SetEmail(email);
        PasswordInput.SetPassword(password);
        LoginButton.Click();
    }
}
