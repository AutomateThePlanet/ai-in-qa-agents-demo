using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test starts logged out, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class CitizenLoginTests : WebTest
{
    private const string CitizenEmail = "john@example.com";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-900: Citizen logs in with valid email and password and is redirected to the citizen
    /// requests page
    /// Source: docs/citizen-portal.md#req-citizen-003-login-and-authentication
    /// Criteria: AC-CITIZEN-PORTAL-011
    /// Observed live: the JWT is stored in localStorage "accessToken"; the citizen menu shows "My Requests".
    /// NOTE: the app differs from the documentation: after login a citizen lands on /dashboard ("All Service
    /// Requests", DashboardRedirect.tsx), not on /citizen/requests. The test asserts the citizen's dashboard.
    /// </summary>
    [Test]
    [ManualTestCase("TC-900")]
    [Category("Smoke")]
    public void Login_AsCitizenWithValidCredentials_StoresJwtAndRedirectsToCitizenDashboard()
    {
        var loginPage = App.GoTo<LoginPage>();

        loginPage.SubmitCredentials(CitizenEmail, Password);

        loginPage.AssertRedirectedToCitizenDashboard();
        loginPage.AssertLoggedIn();
        loginPage.AssertJwtTokenStored();
    }

    /// <summary>
    /// Automates SPECTRA TC-901: Login with a registered email and a wrong password is rejected with an error message
    /// Source: docs/citizen-portal.md#req-citizen-003-login-and-authentication
    /// Observed live: the user stays on /login, the alert [data-testid='cs-login-error'] shows
    /// "Invalid email or password", and no "accessToken" is stored.
    /// </summary>
    [Test]
    [ManualTestCase("TC-901")]
    [Category("Smoke")]
    public void Login_AsCitizenWithWrongPassword_ShowsInvalidCredentialsError()
    {
        var loginPage = App.GoTo<LoginPage>();

        loginPage.SubmitCredentials(CitizenEmail, "wrongPassword1");

        loginPage.AssertLoginRejected("Invalid email or password");
    }
}
