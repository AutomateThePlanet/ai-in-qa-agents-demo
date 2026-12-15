using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test logs in itself, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class FieldAgentWorkOrdersTests : WebTest
{
    // The seeded field agent. TC-500 (and docs/test-data-and-feature-flags.md) name agent1@city.gov, which the
    // seed does not create: logging in with it shows "Invalid email or password".
    private const string FieldAgentEmail = "field.agent@city.gov";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-500: Field agent can access Agent Tasks, Work Orders and Time Tracking but is denied
    /// Admin, Clerk and Supervisor features in the UI and API
    /// Source: docs/field-agent-portal.md#req-agent-001-field-agent-login-and-authorization
    /// Criteria: AC-FIELD-AGENT-PORTAL-001, AC-FIELD-AGENT-PORTAL-002, AC-FIELD-AGENT-PORTAL-004,
    /// AC-FIELD-AGENT-PORTAL-005, AC-FIELD-AGENT-PORTAL-006
    /// Observed live: login redirects to /agent/my-tasks ("Field Agent Dashboard"); the JWT is stored in
    /// localStorage "accessToken"; the agent menu is Dashboard, Resolved Cases and My Tasks (no Work Orders or Time
    /// Tracking item, so those pages are opened by URL: "Work Orders", "Time Tracking"). Opening /admin/testing-flags,
    /// /clerk/inbox or /supervisor/dashboard redirects back to /agent/my-tasks. With the agent's token,
    /// GET /api/v1/admin/flags (Admin) and GET /api/v1/dashboard/overview (Supervisor/Admin) return
    /// 403 FORBIDDEN "Insufficient permissions".
    /// Deviation from TC-500: logs in as field.agent@city.gov instead of agent1@city.gov (not seeded).
    /// </summary>
    [Test]
    [ManualTestCase("TC-500")]
    [Category("Smoke")]
    public void Login_AsFieldAgent_AllowsAgentFeaturesAndDeniesAdminClerkAndSupervisorFeatures()
    {
        // Step 1: log in with valid field agent credentials.
        var loginPage = App.GoTo<LoginPage>();
        loginPage.SubmitCredentials(FieldAgentEmail, Password);

        // Step 2: the agent lands on the agent dashboard with a JWT and the role-specific menu.
        var agentPortal = App.Create<FieldAgentPortalPage>();
        agentPortal.WaitForRedirectAfterLogin();
        Assert.Multiple(() =>
        {
            agentPortal.AssertDashboardOpened();
            agentPortal.AssertJwtTokenStored();
            agentPortal.AssertFieldAgentMenuItemsVisible();
        });

        // Step 3: Agent Tasks (the dashboard above), Work Orders and Time Tracking are accessible.
        agentPortal.OpenWorkOrders();
        agentPortal.AssertWorkOrdersOpened();
        agentPortal.OpenTimeTracking();
        agentPortal.AssertTimeTrackingOpened();

        // Step 4: Admin feature.
        agentPortal.TryOpenForbiddenPath("/admin/testing-flags");
        agentPortal.AssertAccessDenied("/admin/testing-flags");

        // Step 5: Clerk feature.
        agentPortal.TryOpenForbiddenPath("/clerk/inbox");
        agentPortal.AssertAccessDenied("/clerk/inbox");

        // Step 6: Supervisor feature.
        agentPortal.TryOpenForbiddenPath("/supervisor/dashboard");
        agentPortal.AssertAccessDenied("/supervisor/dashboard");

        // Step 7: the API respects the role; the session stays the field agent's.
        Assert.Multiple(() =>
        {
            agentPortal.AssertApiForbidden("GET", "/api/v1/admin/flags");
            agentPortal.AssertApiForbidden("GET", "/api/v1/dashboard/overview");
            agentPortal.AssertSessionIntact();
        });
    }
}
