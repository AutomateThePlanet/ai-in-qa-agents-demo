using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test logs in itself, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class SupervisorAssignmentTests : WebTest
{
    // The seeded supervisor. TC-600 (and docs/supervisor-portal.md) name supervisor1@city.gov, which the seed does
    // not create: logging in with it shows "Invalid email or password".
    private const string SupervisorEmail = "supervisor@city.gov";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-600: Role-based access: supervisor reaches Dashboard, Staff Performance, Quality Review
    /// and Metrics but cannot access admin-only features
    /// Source: docs/supervisor-portal.md#req-super-001-supervisor-login-and-authorization
    /// Criteria: none
    /// Observed live: login redirects to /supervisor/dashboard ("Supervisor Dashboard"); the menu is Dashboard,
    /// Staff Performance, Department Metrics, Quality Reviews, Performance Goals and Assign Tasks. The pages open as
    /// "Staff Performance Management", "Quality Reviews" and "Department Metrics Dashboard". Opening
    /// /admin/testing-flags, /admin/staff or /admin/database redirects back to /supervisor/dashboard. With the
    /// supervisor's token, GET /api/v1/admin/flags returns 403 FORBIDDEN "Insufficient permissions" while
    /// GET /api/v1/dashboard/overview returns 200.
    /// Deviation from TC-600: logs in as supervisor@city.gov instead of supervisor1@city.gov (not seeded).
    /// </summary>
    [Test]
    [ManualTestCase("TC-600")]
    [Category("Smoke")]
    public void Login_AsSupervisor_AllowsSupervisorFeaturesAndDeniesAdminFeatures()
    {
        // Step 1: log in with the supervisor account.
        var loginPage = App.GoTo<LoginPage>();
        loginPage.SubmitCredentials(SupervisorEmail, Password);

        // Step 2: the supervisor lands on the supervisor dashboard with the supervisor menu.
        var supervisorPortal = App.Create<SupervisorPortalPage>();
        supervisorPortal.WaitForRedirectAfterLogin();
        Assert.Multiple(() =>
        {
            supervisorPortal.AssertDashboardOpened();
            supervisorPortal.AssertJwtTokenStored();
            supervisorPortal.AssertSupervisorMenuItemsVisible();
        });

        // Step 3 (valid class: supervisor features): Dashboard, Staff Performance, Quality Review and Metrics.
        supervisorPortal.OpenStaffPerformance();
        supervisorPortal.AssertStaffPerformanceOpened();
        supervisorPortal.OpenQualityReviews();
        supervisorPortal.AssertQualityReviewsOpened();
        supervisorPortal.OpenMetrics();
        supervisorPortal.AssertMetricsOpened();
        supervisorPortal.OpenDashboard();
        supervisorPortal.AssertDashboardOpened();

        // Step 4 (invalid class: admin-only features): the UI routes redirect back to the dashboard.
        foreach (var adminPath in new[] { "/admin/testing-flags", "/admin/staff", "/admin/database" })
        {
            supervisorPortal.TryOpenForbiddenPath(adminPath);
            supervisorPortal.AssertAccessDenied(adminPath);
        }

        // The API enforces the same split: admin-only endpoint forbidden, supervisor endpoint allowed.
        Assert.Multiple(() =>
        {
            supervisorPortal.AssertApiStatus("GET", "/api/v1/admin/flags", 403);
            supervisorPortal.AssertApiStatus("GET", "/api/v1/dashboard/overview", 200);
            supervisorPortal.AssertSupervisorMenuItemsVisible();
        });
    }
}
