using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class FieldAgentPortalPage : WebPage
{
    public const string BaseUrl = "http://localhost:5173";
    public const string ApiBaseUrl = "http://localhost:3101";
    public const string MyTasksPath = "/agent/my-tasks";
    public const string WorkOrdersPath = "/agent/work-orders";
    public const string TimeTrackingPath = "/agent/time-tracking";

    public override string Url => BaseUrl + MyTasksPath;

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        DashboardContainer.ToExists().WaitToBe();
    }

    // After a field agent logs in the app redirects "/" to /agent/my-tasks.
    public void WaitForRedirectAfterLogin()
    {
        App.Navigation.WaitForPartialUrl(MyTasksPath);
        DashboardContainer.ToExists().WaitToBe();
    }

    // The agent menu has no Work Orders / Time Tracking items, so these pages are opened by URL.
    public void OpenWorkOrders()
    {
        NavigateToPath(WorkOrdersPath);
        WorkOrdersContainer.ToExists().WaitToBe();
    }

    public void OpenTimeTracking()
    {
        NavigateToPath(TimeTrackingPath);
        TimeTrackingContainer.ToExists().WaitToBe();
    }

    // Opens a route by typing its URL. For a route of another role the app's ProtectedRoute redirects to "/",
    // which sends the field agent back to /agent/my-tasks; wait for that page to settle.
    public void TryOpenForbiddenPath(string path)
    {
        NavigateToPath(path);
        App.Navigation.WaitForPartialUrl(MyTasksPath);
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
