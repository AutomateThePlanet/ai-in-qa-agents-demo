using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class SupervisorPortalPage : WebPage
{
    public const string BaseUrl = "http://localhost:5173";
    public const string ApiBaseUrl = "http://localhost:3001";
    public const string DashboardPath = "/supervisor/dashboard";
    public const string StaffPerformancePath = "/supervisor/staff-performance";
    public const string QualityReviewsPath = "/supervisor/quality-reviews";
    public const string MetricsPath = "/supervisor/metrics";

    public override string Url => BaseUrl + DashboardPath;

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        DashboardContainer.ToExists().WaitToBe();
    }

    // After a supervisor logs in the app redirects to /supervisor/dashboard.
    public void WaitForRedirectAfterLogin()
    {
        App.Navigation.WaitForPartialUrl(DashboardPath);
        DashboardContainer.ToExists().WaitToBe();
    }

    // The pages are opened by URL: in the live run a WebDriver click on the app-bar links did not navigate
    // (a DOM click did), so URL navigation keeps the test independent of that.
    public void OpenDashboard()
    {
        NavigateToPath(DashboardPath);
        DashboardContainer.ToExists().WaitToBe();
    }

    public void OpenStaffPerformance()
    {
        NavigateToPath(StaffPerformancePath);
        StaffPerformanceContainer.ToExists().WaitToBe();
    }

    public void OpenQualityReviews()
    {
        NavigateToPath(QualityReviewsPath);
        QualityReviewContainer.ToExists().WaitToBe();
    }

    public void OpenMetrics()
    {
        NavigateToPath(MetricsPath);
        MetricsContainer.ToExists().WaitToBe();
    }

    // Opens a route by typing its URL. For an admin-only route the app's ProtectedRoute redirects to "/",
    // which sends the supervisor back to /supervisor/dashboard; wait for that page to settle.
    public void TryOpenForbiddenPath(string path)
    {
        NavigateToPath(path);
        App.Navigation.WaitForPartialUrl(DashboardPath);
        DashboardContainer.ToExists().WaitToBe();
    }

    // Calls the API from the page with the JWT the app stored at login and returns the HTTP status code.
    public int CallApiWithStoredToken(string method, string apiPath)
    {
        var script =
            "var x = new XMLHttpRequest();" +
            $"x.open('{method}', '{ApiBaseUrl}{apiPath}', false);" +
            "x.setRequestHeader('Authorization', 'Bearer ' + window.localStorage.getItem('accessToken'));" +
            "x.send();" +
            "return x.status;";

        return Convert.ToInt32(App.JavaScript.Execute(script));
    }

    public string StoredAccessToken =>
        App.JavaScript.Execute("return window.localStorage.getItem('accessToken');") as string;

    private void NavigateToPath(string path)
    {
        App.Navigation.Navigate(new Uri(BaseUrl + path));
        App.Browser.WaitUntilReady();
    }
}
