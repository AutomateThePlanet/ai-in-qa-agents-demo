using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class RequestDetailPage
{
    private const string Page = "[data-testid='cs-request-detail-page']";
    private const string Main = "[data-testid='cs-request-detail-main']";
    private const string MainXpath = "//div[@data-testid='cs-request-detail-main']";
    private const string InfoXpath = "//div[@data-testid='cs-request-detail-info']";

    public Div PageContainer =>
        App.Components.CreateByCss<Div>(Page);

    public Heading PageHeading =>
        App.Components.CreateByCss<Heading>($"{Page} h1");

    public Button BackButton =>
        App.Components.CreateByCss<Button>("[data-testid='cs-request-detail-back']");

    public Heading RequestTitle =>
        App.Components.CreateByCss<Heading>($"{Main} h5");

    // Reads "Request ID: SR-2024-00133".
    public Div RequestCode =>
        App.Components.CreateByCss<Div>($"{Main} h5 + p");

    // The chips under the title render in this order: priority, status, category. They have no data-testid
    // on this page (RequestDetailPage.tsx renders them inline, not through RequestHeader.tsx).
    public Div PriorityChip =>
        App.Components.CreateByCss<Div>($"{Main} h5 ~ div > .MuiChip-root:nth-child(1)");

    public Div StatusChip =>
        App.Components.CreateByCss<Div>($"{Main} h5 ~ div > .MuiChip-root:nth-child(2)");

    public Div CategoryChip =>
        App.Components.CreateByCss<Div>($"{Main} h5 ~ div > .MuiChip-root:nth-child(3)");

    public Div Description =>
        App.Components.CreateByXpath<Div>($"{MainXpath}//h6[normalize-space()='Description']/following-sibling::p[1]");

    public Heading LocationInformationHeading =>
        App.Components.CreateByXpath<Heading>($"{MainXpath}//h6[normalize-space()='Location Information']");

    public Div StreetAddress =>
        App.Components.CreateByXpath<Div>($"{MainXpath}//p[normalize-space()='Street Address']/following-sibling::p[1]");

    public Div City =>
        App.Components.CreateByXpath<Div>($"{MainXpath}//p[normalize-space()='City']/following-sibling::p[1]");

    public Div LocationDetails =>
        App.Components.CreateByXpath<Div>($"{MainXpath}//p[normalize-space()='Location Details']/following-sibling::p[1]");

    // Submission date: "Created: Dec 10, 2026, 12:44:24 PM".
    public Div CreatedDate =>
        App.Components.CreateByXpath<Div>($"{InfoXpath}//p[starts-with(normalize-space(),'Created:')]");

    // Last updated timestamp: "Updated: Dec 10, 2026, 12:44:24 PM".
    public Div UpdatedDate =>
        App.Components.CreateByXpath<Div>($"{InfoXpath}//p[starts-with(normalize-space(),'Updated:')]");
}
