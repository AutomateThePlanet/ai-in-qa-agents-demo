using Bellatrix.Web;

namespace Demo.WebTests.Pages;

// The field agent portal: My Tasks (/agent/my-tasks, the landing page after login), Work Orders
// (/agent/work-orders) and Time Tracking (/agent/time-tracking). Locators validated live against the running app.
public partial class FieldAgentPortalPage
{
    // Page containers; each one holds the page's h5 heading.
    public Div DashboardContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-field-agent-dashboard']");

    public Heading DashboardHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-field-agent-dashboard'] h5");

    public Div WorkOrdersContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-work-orders-page']");

    public Heading WorkOrdersHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-work-orders-page'] h5");

    public Div TimeTrackingContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-time-tracking-page']");

    public Heading TimeTrackingHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-time-tracking-page'] h5");

    // Field agent app-bar menu items.
    public Anchor DashboardNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-dashboard']");

    public Anchor ResolvedCasesNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-resolved-cases']");

    public Anchor MyTasksNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-my-tasks']");

    // Menu items of the other roles (citizen, clerk, supervisor, admin); a field agent must see none of them.
    public ComponentsList<Anchor> OtherRolesNavLinks =>
        App.Components.CreateAllByCss<Anchor>(
            "[data-testid='cs-nav-my-requests'], [data-testid='cs-nav-new-request'], [data-testid='cs-nav-inbox'], " +
            "[data-testid='cs-nav-supervisor-dashboard'], [data-testid='cs-nav-assign-tasks'], " +
            "[data-testid='cs-nav-staff-management'], [data-testid='cs-nav-database-management'], " +
            "[data-testid='cs-nav-testing-flags']",
            true);
}
