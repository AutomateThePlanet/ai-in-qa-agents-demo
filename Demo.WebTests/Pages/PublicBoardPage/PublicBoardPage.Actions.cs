using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class PublicBoardPage : WebPage
{
    public override string Url => "http://localhost:5173/public";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
    }
}
