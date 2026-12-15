using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class ClerkInboxPage
{
    private const string RequestList = "[data-testid='cs-inbox-request-list']";
    private const string DetailsPanelSelector = "[data-testid='cs-inbox-details-panel']";

    // Each list item has data-testid "cs-inbox-request-{uuid}"; scoping to the list excludes the list itself.
    private const string RequestItem = RequestList + " [data-testid^='cs-inbox-request-']";

    public Div PageContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-clerk-inbox-page']");

    // Left panel.
    public Div RequestListPanel =>
        App.Components.CreateByCss<Div>(RequestList);

    public ComponentsList<Button> RequestItems =>
        App.Components.CreateAllByCss<Button>(RequestItem, true);

    public Button FirstRequestItem =>
        App.Components.CreateByCss<Button>(RequestItem);

    // The first item's request code, e.g. "REQ-2026-985228" (first span of the primary line).
    public Span FirstRequestCode =>
        App.Components.CreateByCss<Span>($"{RequestItem} .MuiListItemText-primary > span > span:first-child");

    // The first item's title (first span of the secondary line).
    public Span FirstRequestTitle =>
        App.Components.CreateByCss<Span>($"{RequestItem} .MuiListItemText-secondary > span:first-child");

    // Right panel.
    public Div DetailsPanel =>
        App.Components.CreateByCss<Div>(DetailsPanelSelector);

    // The selected request's title (MUI Typography h5).
    public Heading DetailsTitle =>
        App.Components.CreateByCss<Heading>($"{DetailsPanelSelector} h5");

    // Clerk app-bar menu items.
    public Anchor DashboardNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-dashboard']");

    public Anchor ResolvedCasesNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-resolved-cases']");

    public Anchor InboxNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-inbox']");

    // Citizen-only menu item; a clerk must not see it.
    public ComponentsList<Anchor> MyRequestsNavLinks =>
        App.Components.CreateAllByCss<Anchor>("[data-testid='cs-nav-my-requests']", true);
}
