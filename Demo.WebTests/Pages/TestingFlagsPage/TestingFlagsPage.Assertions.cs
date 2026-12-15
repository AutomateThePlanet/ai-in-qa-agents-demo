using System;
using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

// NUnit asserts (not Validate*) so a test can wrap several of these in Assert.Multiple and see every failure.
public partial class TestingFlagsPage
{
    public void AssertOpened()
    {
        Assert.That(App.Browser.Url.AbsolutePath, Is.EqualTo("/admin/testing-flags"), "The flag management page URL");
        Assert.That(PageHeading.InnerText.Trim(), Is.EqualTo("Testing Feature Flags"), "The flag management page heading");
    }

    public void AssertFlagsShownUnderCategory(string category)
    {
        var shownCategories = CategoryHeadings.Select(h => h.InnerText.Trim()).ToList();

        Assert.That(shownCategories, Does.Contain(category),
            $"Category '{category}' is not shown. Categories shown: {string.Join(", ", shownCategories)}");

        if (shownCategories.Contains(category))
        {
            Assert.That(FlagRowsInCategory(category).Count(), Is.GreaterThan(0),
                $"Category '{category}' lists no flags.");
        }
    }

    // Master Control is its own section (an alert with its own description and switch), separate from the groups.
    public void AssertMasterControlShownSeparately()
    {
        Assert.That(MasterControlAlert.IsVisible, Is.True, "The Master Control section is not shown.");

        var masterText = MasterControlAlert.InnerText;
        Assert.That(masterText, Does.Contain("Global switch to enable/disable all testing flags at once"),
            "The Master Control flag description");

        var shownCategories = CategoryHeadings.Select(h => h.InnerText.Trim());
        Assert.That(shownCategories, Does.Not.Contain("Master Control"),
            "Master Control should not be listed inside the flag groups.");
    }

    public void AssertEveryFlagHasDescription()
    {
        var rowCount = FlagRows.Count();
        var descriptions = FlagDescriptions.Select(d => d.InnerText.Trim()).ToList();

        Assert.That(rowCount, Is.GreaterThan(0), "No flags are listed.");
        Assert.That(descriptions, Has.Count.EqualTo(rowCount), "Some listed flags have no description line.");
        Assert.That(descriptions, Has.All.Not.Empty, "Some listed flags show an empty description.");
    }

    public void AssertFlagState(string flagKey, bool expectedEnabled)
    {
        Assert.That(IsFlagEnabled(flagKey), Is.EqualTo(expectedEnabled),
            $"Flag {flagKey} should be {(expectedEnabled ? "on" : "off")}.");
    }

    // "Enabled" counts the enabled flags; "Percentage Active" is round(enabled / total * 100).
    public void AssertEnabledStatistics(int expectedEnabled)
    {
        var total = int.Parse(StatisticValue("Total Flags").InnerText.Trim());
        var expectedPercentage = (int)Math.Round(expectedEnabled * 100.0 / total, MidpointRounding.AwayFromZero);

        Assert.That(EnabledFlagsCount, Is.EqualTo(expectedEnabled), "Enabled statistic");
        Assert.That(StatisticValue("Percentage Active").InnerText.Trim(), Is.EqualTo($"{expectedPercentage}%"),
            "Percentage Active statistic");
    }

    // The success snackbar after a toggle (a failed update shows 'Failed to update flag "…"' instead).
    public void AssertToggleConfirmed(string flagName, bool enabled)
    {
        SnackbarMessage.ToExists().WaitToBe();
        Assert.That(SnackbarMessage.InnerText.Trim(), Is.EqualTo($"Flag \"{flagName}\" {(enabled ? "enabled" : "disabled")}"),
            "Toggle confirmation message");
    }

    // Total Flags counts every flag: the listed ones plus Master Control.
    public void AssertStatisticsDisplayed()
    {
        var total = StatisticValue("Total Flags").InnerText.Trim();
        var enabled = StatisticValue("Enabled").InnerText.Trim();
        var highImpact = StatisticValue("High Impact").InnerText.Trim();
        var percentage = StatisticValue("Percentage Active").InnerText.Trim();

        Assert.That(total, Does.Match(@"^\d+$"), "Total Flags statistic");
        Assert.That(enabled, Does.Match(@"^\d+$"), "Enabled statistic");
        Assert.That(highImpact, Does.Match(@"^\d+$"), "High Impact statistic");
        Assert.That(percentage, Does.Match(@"^\d+%$"), "Percentage Active statistic");

        Assert.That(int.Parse(total), Is.EqualTo(FlagRows.Count() + 1),
            "Total Flags should equal the listed flags plus Master Control (all flags are displayed).");
    }
}
