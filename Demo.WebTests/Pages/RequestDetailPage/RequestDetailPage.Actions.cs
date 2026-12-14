using Bellatrix.Web;

namespace Demo.WebTests.Pages;

// Reached by clicking a request (the URL ends with the request's UUID), so it is created with App.Create, not GoTo.
public partial class RequestDetailPage : WebPage
{
    public override string Url => "http://localhost:5173/request/";

    // The request is fetched asynchronously; wait for the main card before reading it.
    public void WaitForRequestToLoad()
    {
        RequestTitle.ToExists().WaitToBe();
    }
}
