using Bellatrix.Web;

namespace Demo.WebTests.Pages;

// The Testing Feature Flags page (/admin/testing-flags) has no data-testid attributes, so the locators below are
// structural (MUI classes) or text-anchored XPath, validated live against the running app.
public partial class TestingFlagsPage
{
    private const string FlagRow = "main .MuiListItemText-root";

    // Admin app-bar menu item that opens this page.
    public Anchor TestingFlagsNavLink =>
        App.Components.CreateByCss<Anchor>("[data-testid='cs-nav-testing-flags']");

    public Heading PageHeading =>
        App.Components.CreateByXpath<Heading>("//h4[contains(normalize-space(),'Testing Feature Flags')]");

    // Master Control is rendered on its own, as an alert above the statistics, not as one of the flag groups.
    public Div MasterControlAlert =>
        App.Components.CreateByXpath<Div>(
            "//div[contains(@class,'MuiAlert-root')][.//div[contains(@class,'MuiAlertTitle-root') and normalize-space()='Master Control']]");

    // The Master Control switch (MUI Switch: a hidden checkbox input). While it is off, every master-controlled flag
    // switch is disabled; in the seeded data all listed flags are master-controlled.
    public CheckBox MasterControlSwitch =>
        App.Components.CreateByXpath<CheckBox>(
            "//div[contains(@class,'MuiAlert-root')][.//div[contains(@class,'MuiAlertTitle-root') and normalize-space()='Master Control']]//input[@type='checkbox']");

    // The on/off switch of the flag whose key is {flagKey}. The row (li.MuiListItem-container) holds the text
    // (with the key shown as "(KEY)") and, as a sibling, the secondary action with the switch.
    public CheckBox FlagSwitch(string flagKey) =>
        App.Components.CreateByXpath<CheckBox>(
            $"//li[contains(@class,'MuiListItem-container')][.//span[normalize-space()='({flagKey})']]//input[@type='checkbox']");

    // The snackbar message shown after every toggle, e.g. Flag "Wrong Avatar Initials" enabled.
    public Div SnackbarMessage =>
        App.Components.CreateByCss<Div>(".MuiSnackbar-root .MuiAlert-message");

    // Statistics cards: "Total Flags", "Enabled", "High Impact", "Percentage Active".
    public Heading StatisticValue(string label) =>
        App.Components.CreateByXpath<Heading>(
            $"//div[contains(@class,'MuiCardContent-root')][p[normalize-space()='{label}']]/h4");

    // One collapsible group per flag category; its header holds the category name in an h6.
    public ComponentsList<Heading> CategoryHeadings =>
        App.Components.CreateAllByCss<Heading>("main .MuiPaper-root > .MuiBox-root h6", true);

    // The flag rows inside the group whose header reads {category}.
    public ComponentsList<Div> FlagRowsInCategory(string category) =>
        App.Components.CreateAllByXpath<Div>(
            $"//h6[normalize-space()='{category}']/ancestor::div[contains(@class,'MuiPaper-root')][1]//div[contains(@class,'MuiListItemText-root')]",
            true);

    // Every listed flag (all categories): name line plus description line.
    public ComponentsList<Div> FlagRows =>
        App.Components.CreateAllByCss<Div>(FlagRow, true);

    // The description line (ListItemText secondary) of every listed flag.
    public ComponentsList<Div> FlagDescriptions =>
        App.Components.CreateAllByCss<Div>($"{FlagRow} .MuiListItemText-secondary", true);
}
