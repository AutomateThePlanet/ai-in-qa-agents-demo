using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class SupervisorPortalPage
{
    private const string JwtPattern = @"^[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+\.[A-Za-z0-9_-]+$";

    public void AssertDashboardOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(DashboardPath), "The page shown to the supervisor");
        DashboardHeading.ValidateInnerTextIs("Supervisor Dashboard");
    }

    public void AssertStaffPerformanceOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(StaffPerformancePath),
            "Staff Performance was not opened");
        StaffPerformanceHeading.ValidateInnerTextIs("Staff Performance Management");
    }

    public void AssertQualityReviewsOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(QualityReviewsPath), "Quality Reviews was not opened");
        QualityReviewHeading.ValidateInnerTextIs("Quality Reviews");
    }

    public void AssertMetricsOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(MetricsPath), "Department Metrics was not opened");
        MetricsHeading.ValidateInnerTextIs("Department Metrics Dashboard");
    }

    // The app stores the JWT it receives at login in localStorage under "accessToken".
    public void AssertJwtTokenStored()
    {
        Assert.That(StoredAccessToken, Does.Match(JwtPattern),
            "localStorage 'accessToken' should hold a JWT (header.payload.signature)");
    }

    public void AssertSupervisorMenuItemsVisible()
    {
        DashboardNavLink.ValidateInnerTextIs("Dashboard");
        StaffPerformanceNavLink.ValidateInnerTextIs("Staff Performance");
        DepartmentMetricsNavLink.ValidateInnerTextIs("Department Metrics");
        QualityReviewsNavLink.ValidateInnerTextIs("Quality Reviews");
        PerformanceGoalsNavLink.ValidateInnerTextIs("Performance Goals");
        AssignTasksNavLink.ValidateInnerTextIs("Assign Tasks");
        Assert.That(AdminNavLinks.Count(), Is.Zero, "Admin menu items are shown to a supervisor.");
    }

    // A forbidden route redirects back to the supervisor's own dashboard; the requested page is never rendered.
    public void AssertAccessDenied(string forbiddenPath)
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo(DashboardPath),
            $"The supervisor was not redirected away from {forbiddenPath}");
        DashboardHeading.ValidateInnerTextIs("Supervisor Dashboard");
    }

    public void AssertApiStatus(string method, string apiPath, int expectedStatus)
    {
        Assert.That(CallApiWithStoredToken(method, apiPath), Is.EqualTo(expectedStatus),
            $"{method} {apiPath} with the supervisor's token");
    }
}
