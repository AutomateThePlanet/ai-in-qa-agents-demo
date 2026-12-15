using Bellatrix.Web;

namespace Demo.WebTests.Pages;

// The supervisor portal: Dashboard (/supervisor/dashboard, the landing page after login), Staff Performance
// (/supervisor/staff-performance), Quality Reviews (/supervisor/quality-reviews) and Department Metrics
// (/supervisor/metrics). Locators validated live against the running app.
public partial class SupervisorPortalPage
{
    // Page containers; each one holds the page's h1 heading.
    public Div DashboardContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-supervisor-dashboard-page']");

    public Heading DashboardHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-supervisor-dashboard-page'] h1");

    public Div StaffPerformanceContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-staff-performance-page']");

    public Heading StaffPerformanceHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-staff-performance-page'] h1");

    public Div QualityReviewContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-quality-review-page']");

    public Heading QualityReviewHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-quality-review-page'] h1");

    public Div MetricsContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-department-metrics-page']");

    public Heading MetricsHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-department-metrics-page'] h1");

    // Supervisor app-bar menu items. The same data-testids exist on hidden items of the mobile drawer
    // (div elements), so the locators are scoped to the header.
    public Anchor DashboardNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-supervisor-dashboard']");

    public Anchor StaffPerformanceNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-staff-performance']");

    public Anchor DepartmentMetricsNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-department-metrics']");

    public Anchor QualityReviewsNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-quality-reviews']");

    public Anchor PerformanceGoalsNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-performance-goals']");

    public Anchor AssignTasksNavLink =>
        App.Components.CreateByCss<Anchor>("header a[data-testid='cs-nav-assign-tasks']");

    // Menu items of the admin role; a supervisor must see none of them.
    public ComponentsList<Anchor> AdminNavLinks =>
        App.Components.CreateAllByCss<Anchor>(
            "header [data-testid='cs-nav-staff-management'], header [data-testid='cs-nav-database-management'], " +
            "header [data-testid='cs-nav-testing-flags']",
            true);
}
