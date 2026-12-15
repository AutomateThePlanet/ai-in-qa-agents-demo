using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class FieldAgentPortalPage
{
    private const string JwtPattern = @"^[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$";

    public void AssertDashboardOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(MyTasksPath), "The page shown to the field agent");
        DashboardHeading.ValidateInnerTextIs("Field Agent Dashboard");
    }

    public void AssertWorkOrdersOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(WorkOrdersPath), "Work Orders was not opened");
        WorkOrdersHeading.ValidateInnerTextIs("Work Orders");
    }

    public void AssertTimeTrackingOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(TimeTrackingPath), "Time Tracking was not opened");
        TimeTrackingHeading.ValidateInnerTextIs("Time Tracking");
    }

    // The app stores the JWT it receives at login in localStorage under "accessToken".
    public void AssertJwtTokenStored()
    {
        Assert.That(StoredAccessToken, Does.Match(JwtPattern),
            "localStorage 'accessToken' should hold a JWT (header.payload.signature)");
    }

    public void AssertFieldAgentMenuItemsVisible()
    {
        DashboardNavLink.ValidateInnerTextIs("Dashboard");
        ResolvedCasesNavLink.ValidateInnerTextIs("Resolved Cases");
        MyTasksNavLink.ValidateInnerTextIs("My Tasks");
        Assert.That(OtherRolesNavLinks.Count(), Is.Zero,
            "Menu items of the citizen, clerk, supervisor or admin role are shown to a field agent.");
    }

    // A forbidden route redirects back to the agent's own dashboard; the requested page is never rendered.
    public void AssertAccessDenied(string forbiddenPath)
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(MyTasksPath),
            $"The field agent was not redirected away from {forbiddenPath}");
        DashboardHeading.ValidateInnerTextIs("Field Agent Dashboard");
    }

    public void AssertApiForbidden(string method, string apiPath)
    {
        Assert.That(CallApiWithStoredToken(method, apiPath), Is.EqualTo(403),
            $"{method} {apiPath} with the field agent's token");
    }

    // The session is still the field agent's: the token is kept and the agent's menu is unchanged.
    public void AssertSessionIntact()
    {
        AssertJwtTokenStored();
        AssertFieldAgentMenuItemsVisible();
    }
}
