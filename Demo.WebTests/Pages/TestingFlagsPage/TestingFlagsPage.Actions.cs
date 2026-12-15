using System;
using Bellatrix.Utilities;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class TestingFlagsPage : WebPage
{
    public override string Url => "http://localhost:5173/admin/testing-flags";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        WaitForFlagsToLoad();
    }

    // An admin lands on /admin/database after login; the page is opened from the "Testing Flags" menu item.
    public void OpenFromAdminMenu()
    {
        App.Navigation.WaitForPartialUrl("/admin/");
        TestingFlagsNavLink.Click();
        App.Navigation.WaitForPartialUrl("/admin/testing-flags");
        WaitForFlagsToLoad();
    }

    public bool IsFlagEnabled(string flagKey) => FlagSwitch(flagKey).IsChecked;

    public int EnabledFlagsCount => int.Parse(StatisticValue("Enabled").InnerText.Trim());

    // Turns Master Control on or off (no-op when it is already in that state) and waits for the statistics refresh.
    public void SetMasterControl(bool enabled)
    {
        if (MasterControlSwitch.IsChecked == enabled)
        {
            return;
        }

        var enabledBefore = EnabledFlagsCount;
        MasterControlSwitch.Check(enabled);
        WaitFor(() => MasterControlSwitch.IsChecked == enabled && EnabledFlagsCount != enabledBefore);
    }

    // Clicks the flag's switch, then waits (without failing) for the switch to flip and the "Enabled" statistic to
    // change, so the assertions that follow report the actual values if either never happens.
    public void ToggleFlag(string flagKey)
    {
        var wasEnabled = IsFlagEnabled(flagKey);
        var enabledBefore = EnabledFlagsCount;

        FlagSwitch(flagKey).Check(!wasEnabled);

        WaitFor(() => IsFlagEnabled(flagKey) != wasEnabled && EnabledFlagsCount != enabledBefore);
    }

    // Reloads the page and waits for the flags, to check a change was saved and not only rendered.
    public void Reload()
    {
        App.Browser.Refresh();
        App.Browser.WaitUntilReady();
        WaitForFlagsToLoad();
    }

    private static void WaitFor(Func<bool> condition) =>
        Wait.ForConditionUntilTimeout(condition, totalRunTimeoutMilliseconds: 10000, sleepTimeMilliseconds: 100);

    // The statistics and the flag list are fetched asynchronously after the heading renders.
    public void WaitForFlagsToLoad()
    {
        PageHeading.ToExists().WaitToBe();
        StatisticValue("Total Flags").ToExists().WaitToBe();
        App.Components.CreateByCss<Div>(FlagRow).ToExists().WaitToBe();
    }
}
