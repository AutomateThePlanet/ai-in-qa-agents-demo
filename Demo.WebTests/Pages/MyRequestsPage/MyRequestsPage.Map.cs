using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class MyRequestsPage
{
    private const string Page = "[data-testid='cs-citizen-requests-page']";
    private const string Grid = "[data-testid='cs-citizen-requests-grid']";

    public Div PageContainer =>
        App.Components.CreateByCss<Div>(Page);

    public Heading Title =>
        App.Components.CreateByCss<Heading>($"{Page} h1");

    public Button CreateNewRequestButton =>
        App.Components.CreateByCss<Button>("[data-testid='cs-requests-new-button']");

    // The filter panel is the MUI Card between the page header and the grid.
    public Div FilterPanel =>
        App.Components.CreateByCss<Div>($"{Page} .MuiCard-root");

    public Heading FilterPanelHeading =>
        App.Components.CreateByCss<Heading>($"{Page} .MuiCard-root h6");

    public Div FilterSearchField =>
        App.Components.CreateByCss<Div>($"{Page} .MuiCard-root [data-testid='cs-requests-search']");

    public Div RequestsGrid =>
        App.Components.CreateByCss<Div>(Grid);

    // Cached: without it each list item re-runs the list locator and reads the first header only.
    public ComponentsList<Div> ColumnHeaderTitles =>
        App.Components.CreateAllByCss<Div>($"{Grid} .MuiDataGrid-columnHeaderTitle", true);

    public ComponentsList<Div> GridRows =>
        App.Components.CreateAllByCss<Div>($"{Grid} .MuiDataGrid-row");

    public Div FirstGridRow =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiDataGrid-row");

    public Div FirstRowCodeCell =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiDataGrid-row [data-field='code']");

    // Clicking the title cell opens the request detail page (the Actions cell holds its own buttons).
    // Typed as Button because BELLATRIX's Div has no Click.
    public Button FirstRowTitleCell =>
        App.Components.CreateByCss<Button>($"{Grid} .MuiDataGrid-row [data-field='title']");

    // Cached: the Created Date cells ("Dec 15, 2026") of every row on the current page, top to bottom.
    public ComponentsList<Div> CreatedDateCells =>
        App.Components.CreateAllByCss<Div>($"{Grid} .MuiDataGrid-row [data-field='createdAt']", true);

    public Div FirstRowPriorityCell =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiDataGrid-row [data-field='priority']");

    public Div FirstRowStatusCell =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiDataGrid-row [data-field='status']");

    public Div RowsPerPageSelect =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiTablePagination-select");

    public Div DisplayedRowsLabel =>
        App.Components.CreateByCss<Div>($"{Grid} .MuiTablePagination-displayedRows");

    public Button NextPageButton =>
        App.Components.CreateByCss<Button>($"{Grid} button[aria-label='Next Page']");

    public Button PreviousPageButton =>
        App.Components.CreateByCss<Button>($"{Grid} button[aria-label='Previous Page']");
}
