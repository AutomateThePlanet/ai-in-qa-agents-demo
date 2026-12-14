using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class ClerkInboxPage : WebPage
{
    public override string Url => "http://localhost:5173/clerk/inbox";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        WaitForRequestsToLoad();
    }

    // After a clerk logs in the app redirects to /clerk/inbox and fetches the list asynchronously.
    public void WaitForRedirectAfterLogin()
    {
        App.Navigation.WaitForPartialUrl("/clerk/inbox");
        WaitForRequestsToLoad();
    }

    public void WaitForRequestsToLoad()
    {
        FirstRequestItem.ToExists().WaitToBe();
    }

    // Reads the first list item's code and title, then clicks it.
    public (string Code, string Title) SelectFirstRequest()
    {
        var code = FirstRequestCode.InnerText.Trim();
        var title = FirstRequestTitle.InnerText.Trim();

        FirstRequestItem.Click();

        // The details panel loads the request asynchronously; wait until it shows the selected one.
        DetailsPanel.ValidateInnerTextContains($"Request ID: {code}");

        return (code, title);
    }
}
