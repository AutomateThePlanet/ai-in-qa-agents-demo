using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class PublicBoardPage
{
    public void AssertDisplayedWithoutLogin()
    {
        // Still on /public: the visitor was not redirected to /login.
        AssertUrlPath("/public");
        BoardContainer.ValidateIsVisible();
        BoardHeading.ValidateInnerTextIs("Public Service Requests Board");
        LoginToSubmitRequestLink.ValidateIsVisible();
    }
}
