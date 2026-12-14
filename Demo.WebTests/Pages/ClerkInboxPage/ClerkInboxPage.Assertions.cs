using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class ClerkInboxPage
{
    public void AssertOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo("/clerk/inbox"), "The page shown after the clerk logged in");
        PageContainer.ValidateIsVisible();
    }

    // The app stores the JWT it receives at login in localStorage under "accessToken".
    public void AssertJwtTokenStored()
    {
        var token = App.JavaScript.Execute("return window.localStorage.getItem('accessToken');") as string;
        Assert.That(token, Does.Match(@"^[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$"),
            "localStorage 'accessToken' should hold a JWT (header.payload.signature)");
    }

    public void AssertClerkMenuItemsVisible()
    {
        DashboardNavLink.ValidateInnerTextIs("Dashboard");
        ResolvedCasesNavLink.ValidateInnerTextIs("Resolved Cases");
        InboxNavLink.ValidateInnerTextIs("Inbox");
        Assert.That(MyRequestsNavLinks.Count(), Is.Zero, "The citizen-only My Requests menu item is shown to a clerk.");
    }

    // Split view: the request list is the left panel, the details panel sits to its right.
    public void AssertSplitViewLayout()
    {
        RequestListPanel.ValidateIsVisible();
        DetailsPanel.ValidateIsVisible();
        Assert.That(RequestItems.Count(), Is.GreaterThan(0), "The request list is empty.");

        var listRight = RequestListPanel.Location.X + RequestListPanel.Size.Width;
        Assert.That(DetailsPanel.Location.X, Is.GreaterThanOrEqualTo(listRight),
            "The details panel is not to the right of the request list.");

        DetailsPanel.ValidateInnerTextIs("Select a request to view details");
    }

    public void AssertRequestDetailsShown(string code, string title)
    {
        DetailsTitle.ValidateInnerTextIs(title);
        DetailsPanel.ValidateInnerTextContains($"Request ID: {code}");
        DetailsPanel.ValidateInnerTextContains("Description");
        DetailsPanel.ValidateInnerTextContains("Location Information");
        DetailsPanel.ValidateInnerTextContains("Contact Information");
        DetailsPanel.ValidateInnerTextContains("Attachments");
        DetailsPanel.ValidateInnerTextContains("Request Details");

        Assert.That(FirstRequestItem.GetAttribute("class"), Does.Contain("Mui-selected"),
            "The selected request is not highlighted in the list.");
    }
}
