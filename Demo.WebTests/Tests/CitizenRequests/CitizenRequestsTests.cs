using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test logs in itself, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class CitizenRequestsTests : WebTest
{
    private const string CitizenEmail = "john@example.com";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-100: Citizen submits a new request through all 5 form steps and receives a unique ID
    /// Source: docs/citizen-portal.md#req-citizen-004-multi-step-request-form
    /// Criteria: AC-CITIZEN-PORTAL-020, AC-CITIZEN-PORTAL-021, AC-CITIZEN-PORTAL-023, AC-CITIZEN-PORTAL-024,
    /// AC-CITIZEN-PORTAL-027
    /// NOTE: the app differs from the documentation, so these parts of the test case are not asserted
    /// (observed live on /citizen/requests/new and in the components/forms/*Step.tsx files):
    /// - Step 2 has no country field (so no USA default) and no state/province field, and it shows a Leaflet map;
    ///   it requires a Location Description instead;
    /// - Step 3's email is empty, not pre-populated from the profile; there is no "best time to contact" field,
    ///   and the phone number is required;
    /// - Step 4 has no additional notes or reference number fields; the terms checkbox is on Step 4, not Step 5;
    /// - Step 5 shows the summary but has no per-section edit buttons (only the wizard's Back button);
    /// - the success message does not show the ID; the ID is read from My Requests after the redirect.
    /// </summary>
    [Test]
    [ManualTestCase("TC-100")]
    [Category("Smoke")]
    public void SubmitNewRequest_ThroughAllFiveSteps_CreatesRequestWithUniqueId()
    {
        const string title = "Broken streetlight on Main Street";
        const string description = "The streetlight in front of house number 42 on Main Street has been off for a week.";
        const string streetAddress = "42 Main Street";
        const string city = "Springfield";
        const string postalCode = "12345";
        const string locationDescription = "In front of house number 42";
        const string phone = "234-567-8900";

        var loginPage = App.GoTo<LoginPage>();
        loginPage.Login(CitizenEmail, Password);

        var newRequestPage = App.GoTo<NewRequestPage>();

        newRequestPage.AssertPriorityDefaultsToMedium();
        newRequestPage.FillBasicInformation(title, description, "roads-and-infrastructure", "MEDIUM");
        newRequestPage.GoToNextStep(newRequestPage.Step2Location);

        newRequestPage.FillLocation(streetAddress, city, postalCode, locationDescription);
        newRequestPage.GoToNextStep(newRequestPage.Step3Contact);

        newRequestPage.AssertContactMethodDefaultsToEmail();
        newRequestPage.FillContact(CitizenEmail, phone);
        newRequestPage.GoToNextStep(newRequestPage.Step4AdditionalDetails);

        newRequestPage.AgreeToTerms();
        newRequestPage.GoToNextStep(newRequestPage.Step5Review);

        newRequestPage.AssertReviewSummary(title, "Roads & Infrastructure", "MEDIUM", description,
            streetAddress, city, postalCode, locationDescription, CitizenEmail, phone);

        var loadingIndicatorShown = newRequestPage.SubmitAndWatchForLoadingIndicator();
        newRequestPage.AssertSubmitSucceeded(loadingIndicatorShown);

        newRequestPage.WaitForRedirectToMyRequests();
        var myRequestsPage = App.Create<MyRequestsPage>();
        myRequestsPage.WaitForRequestsToLoad();
        myRequestsPage.AssertNewestRequestHasUniqueId(title);
    }

    /// <summary>
    /// Automates SPECTRA TC-106: My Requests page lists the citizen's requests with the documented layout and columns
    /// Source: docs/citizen-portal.md#req-citizen-007-my-requests-page
    /// Criteria: AC-CITIZEN-PORTAL-043, AC-CITIZEN-PORTAL-044, AC-CITIZEN-PORTAL-045
    /// NOTE: the app differs from the documentation, so these parts of the expected result are not asserted
    /// (observed live on /citizen/requests, CitizenRequestsPage.tsx and citizenRequestColumns.tsx):
    /// - the button reads "New Request", not "Create New Request";
    /// - the columns are Request ID, Title, Category, Priority, Status, Created Date, Upvotes, Last Updated, Actions:
    ///   there is no "Code", "Date" or "Comments" column;
    /// - the filter panel is a plain card with no collapse toggle;
    /// - the default sort by ID descending cannot be observed: IDs are UUIDs that the grid does not show.
    /// </summary>
    [Test]
    [ManualTestCase("TC-106")]
    [Category("Smoke")]
    public void OpenMyRequests_AsCitizen_DisplaysDocumentedLayoutAndColumns()
    {
        var loginPage = App.GoTo<LoginPage>();
        loginPage.Login(CitizenEmail, Password);

        var myRequestsPage = App.GoTo<MyRequestsPage>();

        myRequestsPage.AssertTitleAndCreateButtonAtTopRight();
        myRequestsPage.AssertFilterPanelDisplayed();
        myRequestsPage.AssertGridColumnsInclude("Title", "Category", "Priority", "Status", "Upvotes");
        myRequestsPage.AssertPaginationWithPageSize(10);
    }

    /// <summary>
    /// Automates SPECTRA TC-107: Clicking a My Requests row opens the request detail with status, priority, category and location
    /// Source: docs/citizen-portal.md#req-citizen-007-my-requests-page, docs/citizen-portal.md#req-citizen-008-request-detail-view
    /// Criteria: AC-CITIZEN-PORTAL-046, AC-CITIZEN-PORTAL-049, AC-CITIZEN-PORTAL-051
    /// NOTE: the app differs from the documentation, so this part of the expected result is not asserted
    /// (observed live on /request/{id} and in RequestDetailPage.tsx): the page has no status history timeline.
    /// The page shows one combined "Request ID: SR-..." line, which covers "request ID and code".
    /// </summary>
    [Test]
    [ManualTestCase("TC-107")]
    [Category("Smoke")]
    public void ClickMyRequestsRow_AsCitizen_OpensRequestDetailWithAllInformation()
    {
        var loginPage = App.GoTo<LoginPage>();
        loginPage.Login(CitizenEmail, Password);

        var myRequestsPage = App.GoTo<MyRequestsPage>();
        var request = myRequestsPage.OpenFirstRequest();

        var requestDetailPage = App.Create<RequestDetailPage>();
        requestDetailPage.WaitForRequestToLoad();

        requestDetailPage.AssertOpened();
        requestDetailPage.AssertIdTitleAndDescription(request.Code, request.Title);
        requestDetailPage.AssertStatusPriorityAndCategory(request.Priority, request.Status);
        requestDetailPage.AssertDatesAndLocation();
        requestDetailPage.AssertBackToListButtonDisplayed();
    }

    /// <summary>
    /// Automates SPECTRA TC-114: My Requests lists the citizen's requests newest first by default
    /// Source: docs/citizen-portal.md#req-citizen-007-my-requests-page, docs/api.md#get-apirequests,
    /// docs/test-data-and-feature-flags.md#1-bug-simulation-flags
    /// Criteria: AC-CITIZEN-PORTAL-044, AC-API-021, AC-TEST-DATA-AND-FEATURE-FLAGS-016
    /// NOTE: the app differs from the test case, so the expected result is asserted as follows
    /// (observed live on /citizen/requests, citizenRequestColumns.tsx and the API's GET /requests):
    /// - there is no "Date" column; the test reads "Created Date", which shows the day only ("Dec 15, 2026"),
    ///   so requests created on the same day cannot be ordered: the test asserts the first row's date is on or
    ///   after the second row's, and that the whole page is in non-increasing date order;
    /// - the test leaves UI_WrongDefaultSort untouched (default false). The UI sends sort=id:desc, which the API
    ///   serves as createdAt desc; the flag only reacts to sort=createdAt:desc.
    /// </summary>
    [Test]
    [ManualTestCase("TC-114")]
    [Category("Regression")]
    public void OpenMyRequests_WithDefaultSort_ListsRequestsNewestFirst()
    {
        var loginPage = App.GoTo<LoginPage>();
        loginPage.Login(CitizenEmail, Password);

        var myRequestsPage = App.GoTo<MyRequestsPage>();

        myRequestsPage.AssertListedNewestFirst();
    }

    /// <summary>
    /// Automates SPECTRA TC-112: Citizen adds a comment that appears immediately with author name and timestamp
    /// Source: docs/citizen-portal.md#req-citizen-013-comment-system
    /// Criteria: AC-CITIZEN-PORTAL-072, AC-CITIZEN-PORTAL-073
    /// NOTE: the app differs from the documentation, so these parts of the expected result are not asserted as
    /// written (observed live on /request/{id} and /citizen/requests, RequestDetailPage.tsx, citizenRequestColumns.tsx
    /// and the API's GET /requests/{id}):
    /// - the comment text field appears only after clicking "Add Comment"; the Submit button is a send icon;
    /// - the comments list is newest first, not oldest first, so the test asserts time order newest first and
    ///   the new comment at the top;
    /// - the My Requests grid has no comment count column, so the count is checked in the detail page's
    ///   "Comments (N)" heading instead.
    /// </summary>
    [Test]
    [ManualTestCase("TC-112")]
    [Category("Regression")]
    public void AddComment_OnRequestDetail_AppearsImmediatelyWithAuthorAndTimestamp()
    {
        const string comment = "The streetlight is still not working this evening.";
        const string citizenName = "John Doe";

        var loginPage = App.GoTo<LoginPage>();
        loginPage.Login(CitizenEmail, Password);

        var myRequestsPage = App.GoTo<MyRequestsPage>();
        myRequestsPage.OpenFirstRequest();

        var requestDetailPage = App.Create<RequestDetailPage>();
        requestDetailPage.WaitForRequestToLoad();
        var commentCountBefore = requestDetailPage.GetCommentCount();

        requestDetailPage.AddComment(comment);

        requestDetailPage.AssertCommentPostedAtTop(comment, citizenName, commentCountBefore + 1);
        requestDetailPage.AssertCommentsInTimeOrderNewestFirst();

        requestDetailPage.BackToList();
        myRequestsPage.WaitForRequestsToLoad();
        myRequestsPage.AssertOpened();
    }
}
