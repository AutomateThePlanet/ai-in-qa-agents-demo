using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test logs in itself, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class ClerkInboxTests : WebTest
{
    private const string ClerkEmail = "mary.clerk@city.gov";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-400: Clerk login redirects to the Clerk Inbox split view with the request list left and
    /// details panel right
    /// Source: docs/clerk-portal.md#req-clerk-001-clerk-login-and-access-control,
    /// docs/clerk-portal.md#req-clerk-002-split-view-layout
    /// Criteria: AC-CLERK-PORTAL-001, AC-CLERK-PORTAL-002, AC-CLERK-PORTAL-011
    /// Observed live: the JWT is stored in localStorage "accessToken"; the clerk menu items are Dashboard,
    /// Resolved Cases and Inbox; before a selection the details panel reads "Select a request to view details".
    /// </summary>
    [Test]
    [ManualTestCase("TC-400")]
    [Category("Smoke")]
    public void Login_AsClerk_RedirectsToInboxSplitViewAndShowsSelectedRequestDetails()
    {
        var loginPage = App.GoTo<LoginPage>();
        loginPage.SubmitCredentials(ClerkEmail, Password);

        var inboxPage = App.Create<ClerkInboxPage>();
        inboxPage.WaitForRedirectAfterLogin();

        inboxPage.AssertOpened();
        inboxPage.AssertJwtTokenStored();
        inboxPage.AssertClerkMenuItemsVisible();
        inboxPage.AssertSplitViewLayout();

        var request = inboxPage.SelectFirstRequest();

        inboxPage.AssertRequestDetailsShown(request.Code, request.Title);
    }
}
