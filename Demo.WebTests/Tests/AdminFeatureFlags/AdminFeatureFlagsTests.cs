using Bellatrix.Web;
using Bellatrix.Web.NUnit;
using Demo.WebTests.Pages;
using NUnit.Framework;

namespace Demo.WebTests.Tests;

[TestFixture]
// RestartEveryTime: each test logs in itself, so no auth state may leak in from a reused browser.
[Browser(BrowserType.Chrome, Lifecycle.RestartEveryTime)]
public class AdminFeatureFlagsTests : WebTest
{
    private const string AdminEmail = "admin@city.gov";
    private const string Password = "password123";

    /// <summary>
    /// Automates SPECTRA TC-701: Flag management page lists all flags with descriptions grouped by the five
    /// categories
    /// Source: docs/admin-portal.md#req-admin-002-feature-flag-configuration
    /// Criteria: AC-ADMIN-PORTAL-011, AC-ADMIN-PORTAL-012, AC-ADMIN-PORTAL-016
    /// Observed live: the admin menu item "Testing Flags" opens /admin/testing-flags ("Testing Feature Flags").
    /// Master Control is a separate alert; the flags are grouped as Authentication, Notifications, Search,
    /// ServiceRequests and UI/UX (50 flags, each with a description); statistics read Total Flags 51, Enabled,
    /// High Impact, Percentage Active.
    /// Deviation from TC-701: the test case (and docs/admin-portal.md) name the categories Bug Simulation, Feature
    /// Toggle, Performance Testing and Testing Mode, which the app does not show. Steps 2-5 are checked against the
    /// categories the app actually renders; the docs and the test case were intentionally left unchanged.
    /// </summary>
    [Test]
    [ManualTestCase("TC-701")]
    [Category("Smoke")]
    public void FlagManagement_AsAdmin_ListsFlagsWithDescriptionsGroupedByCategoryAndShowsStatistics()
    {
        var loginPage = App.GoTo<LoginPage>();
        loginPage.SubmitCredentials(AdminEmail, Password);

        var flagsPage = App.Create<TestingFlagsPage>();
        flagsPage.OpenFromAdminMenu();

        // Assert.Multiple so one run reports every missing category plus the remaining checks.
        Assert.Multiple(() =>
        {
            flagsPage.AssertOpened();
            // Steps 2-5: the flag categories as rendered by the app (see the deviation note above).
            flagsPage.AssertFlagsShownUnderCategory("Authentication");
            flagsPage.AssertFlagsShownUnderCategory("Notifications");
            flagsPage.AssertFlagsShownUnderCategory("Search");
            flagsPage.AssertFlagsShownUnderCategory("ServiceRequests");
            flagsPage.AssertFlagsShownUnderCategory("UI/UX");
            flagsPage.AssertMasterControlShownSeparately();
            flagsPage.AssertEveryFlagHasDescription();
            flagsPage.AssertStatisticsDisplayed();
        });
    }

    /// <summary>
    /// Automates SPECTRA TC-700: Admin toggles an individual feature flag on and off and the change takes effect
    /// immediately
    /// Source: docs/admin-portal.md#req-admin-002-feature-flag-configuration
    /// Criteria: AC-ADMIN-PORTAL-013, AC-ADMIN-PORTAL-016, AC-ADMIN-PORTAL-020
    /// Observed live: every listed flag is master-controlled, so its switch is disabled while Master Control is off
    /// (the seeded state). The test turns Master Control on first and restores the original states at the end.
    /// Toggling "Wrong Avatar Initials" shows 'Flag "Wrong Avatar Initials" enabled' / '... disabled' and moves the
    /// Enabled statistic by one (e.g. 1 → 2, Percentage Active 2% → 4%); the new state survives a page reload.
    /// "Takes effect instantly / no instability" is checked as: the change is saved (still there after a reload),
    /// the success message is shown (not the failure one) and the page keeps working.
    /// </summary>
    [Test]
    [ManualTestCase("TC-700")]
    [Category("Smoke")]
    public void ToggleFeatureFlag_OnAndBack_ChangesStateImmediatelyAndUpdatesStatistics()
    {
        const string flagKey = "USER_AVATAR_SHOWS_WRONG_INITIALS";
        const string flagName = "Wrong Avatar Initials";

        var loginPage = App.GoTo<LoginPage>();
        loginPage.SubmitCredentials(AdminEmail, Password);

        var flagsPage = App.Create<TestingFlagsPage>();
        flagsPage.OpenFromAdminMenu();

        var masterWasEnabled = flagsPage.MasterControlSwitch.IsChecked;
        flagsPage.SetMasterControl(true);

        // Step 1: note the flag's state and the statistics.
        var originalState = flagsPage.IsFlagEnabled(flagKey);
        var enabledBefore = flagsPage.EnabledFlagsCount;
        var toggledState = !originalState;
        var enabledAfterToggle = enabledBefore + (toggledState ? 1 : -1);

        try
        {
            // Steps 2-3: toggle to the opposite state; the switch and the statistics change straight away.
            flagsPage.ToggleFlag(flagKey);
            Assert.Multiple(() =>
            {
                flagsPage.AssertFlagState(flagKey, toggledState);
                flagsPage.AssertToggleConfirmed(flagName, toggledState);
                flagsPage.AssertEnabledStatistics(enabledAfterToggle);
            });

            // Step 4: the change took effect (saved on the server) and the page still works after a reload.
            flagsPage.Reload();
            Assert.Multiple(() =>
            {
                flagsPage.AssertOpened();
                flagsPage.AssertFlagState(flagKey, toggledState);
                flagsPage.AssertEnabledStatistics(enabledAfterToggle);
            });

            // Steps 5-6: toggle back; the original state and statistics return.
            flagsPage.ToggleFlag(flagKey);
            Assert.Multiple(() =>
            {
                flagsPage.AssertFlagState(flagKey, originalState);
                flagsPage.AssertToggleConfirmed(flagName, originalState);
                flagsPage.AssertEnabledStatistics(enabledBefore);
            });
        }
        finally
        {
            // Leave the shared flag data as found, even when an assertion failed mid-way.
            if (flagsPage.IsFlagEnabled(flagKey) != originalState)
            {
                flagsPage.ToggleFlag(flagKey);
            }

            flagsPage.SetMasterControl(masterWasEnabled);
        }
    }
}
