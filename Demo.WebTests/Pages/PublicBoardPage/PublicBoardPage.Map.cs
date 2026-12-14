using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class PublicBoardPage
{
    public Div BoardContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-public-board-page']");

    public Heading BoardHeading =>
        App.Components.CreateByCss<Heading>("[data-testid='cs-public-board-page'] h1");

    public Anchor LoginToSubmitRequestLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-public-board-page'] a[href='/login']");
}
