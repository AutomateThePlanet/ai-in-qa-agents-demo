using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: the board must be opened by an anonymous visitor, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class PublicBoardTests : WebTest
{
    /// <summary>
    /// Automates SPECTRA TC-300: Anonymous visitor opens /public and sees the public requests list without logging in
    /// Source: docs/citizen-portal.md#req-citizen-011-public-board-access
    /// Criteria: AC-CITIZEN-PORTAL-064
    /// NOTE: the "shows the list of public requests" part is not asserted: the app's /public page
    /// (PublicBoardPage.tsx) renders no request list, so there is no element to locate.
    /// </summary>
    [Test]
    [ManualTestCase("TC-300")]
    [Category("Smoke")]
    public void OpenPublicBoard_AsAnonymousVisitor_DisplaysBoardWithoutLogin()
    {
        var publicBoardPage = App.GoTo<PublicBoardPage>();

        publicBoardPage.AssertDisplayedWithoutLogin();
    }
}
