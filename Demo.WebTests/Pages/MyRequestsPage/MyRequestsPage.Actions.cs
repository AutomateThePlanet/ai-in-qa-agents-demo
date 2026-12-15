using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class MyRequestsPage : WebPage
{
    public override string Url => "http://localhost:5173/citizen/requests";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        WaitForRequestsToLoad();
    }

    // The grid fetches the requests asynchronously; wait for the first row before reading it.
    public void WaitForRequestsToLoad()
    {
        FirstGridRow.ToExists().WaitToBe();
    }

    // Reads the first row's values, then clicks the row; the app navigates to /request/{id}.
    public (string Code, string Title, string Priority, string Status) OpenFirstRequest()
    {
        var row = (
            FirstRowCodeCell.InnerText.Trim(),
            FirstRowTitleCell.InnerText.Trim(),
            FirstRowPriorityCell.InnerText.Trim(),
            FirstRowStatusCell.InnerText.Trim());

        FirstRowTitleCell.Click();
        App.Navigation.WaitForPartialUrl("/request/");

        return row;
    }
}
