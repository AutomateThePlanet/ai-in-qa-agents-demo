using System;
using System.Globalization;
using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class MyRequestsPage
{
    public void AssertOpened()
    {
        AssertLandedOnPage("/citizen/requests");
        Title.ValidateInnerTextIs("My Requests");
    }

    public void AssertTitleAndCreateButtonAtTopRight()
    {
        Title.ValidateInnerTextIs("My Requests");
        CreateNewRequestButton.ValidateIsVisible();

        // "Top right": the button sits to the right of the title, on the same row.
        var titleCenterY = Title.Location.Y + (Title.Size.Height / 2);
        var buttonCenterY = CreateNewRequestButton.Location.Y + (CreateNewRequestButton.Size.Height / 2);
        Assert.That(CreateNewRequestButton.Location.X, Is.GreaterThan(Title.Location.X + Title.Size.Width),
            "The Create New Request button is not to the right of the page title.");
        Assert.That(Math.Abs(buttonCenterY - titleCenterY), Is.LessThan(Title.Size.Height),
            "The Create New Request button is not on the same row as the page title.");
    }

    public void AssertFilterPanelDisplayed()
    {
        FilterPanel.ValidateIsVisible();
        FilterPanelHeading.ValidateInnerTextIs("Filter Requests");
        FilterSearchField.ValidateIsVisible();
    }

    public void AssertGridColumnsInclude(params string[] expectedColumns)
    {
        RequestsGrid.ValidateIsVisible();
        var actualColumns = ColumnHeaderTitles.Select(c => c.InnerText.Trim()).ToList();
        Assert.That(actualColumns, Is.SupersetOf(expectedColumns),
            $"Grid columns were: {string.Join(", ", actualColumns)}");
    }

    // The grid lists the newest request first. A new request gets a code like "REQ-2026-683979"
    // (the seeded requests use "SR-2024-00133"); the new code must not repeat any other code on the page.
    public void AssertNewestRequestHasUniqueId(string expectedTitle)
    {
        FirstRowTitleCell.ValidateInnerTextIs(expectedTitle);

        var newCode = FirstRowCodeCell.InnerText.Trim();
        Assert.That(newCode, Does.Match(@"^REQ-\d{4}-\d+$"), "The new request's ID");

        var codes = App.Components.CreateAllByCss<Div>($"{Grid} .MuiDataGrid-row [data-field='code']", true)
            .Select(c => c.InnerText.Trim())
            .ToList();
        Assert.That(codes.Count(c => c == newCode), Is.EqualTo(1),
            $"The request ID {newCode} is not unique among the listed requests: {string.Join(", ", codes)}");
    }

    // The Created Date column shows the day only ("MMM dd, yyyy"), so requests created on the same day cannot be
    // told apart: newest first means every row's date is on or before the date of the row above it.
    public void AssertListedNewestFirst()
    {
        var dates = CreatedDateCells
            .Select(c => c.InnerText.Trim())
            .Select(d => DateTime.ParseExact(d, "MMM dd, yyyy", CultureInfo.InvariantCulture))
            .ToList();
        var listed = string.Join(", ", dates.Select(d => d.ToString("yyyy-MM-dd")));

        Assert.That(dates.Count, Is.GreaterThanOrEqualTo(2), $"At least two requests must be listed; found: {listed}");
        Assert.That(dates[0], Is.GreaterThanOrEqualTo(dates[1]),
            $"The first row was created before the second row. Created dates: {listed}");
        Assert.That(dates, Is.Ordered.Descending, $"The requests are not listed newest first. Created dates: {listed}");
    }

    public void AssertPaginationWithPageSize(int expectedPageSize)
    {
        RowsPerPageSelect.ValidateInnerTextIs(expectedPageSize.ToString());
        DisplayedRowsLabel.ValidateIsVisible();
        NextPageButton.ValidateIsVisible();
        PreviousPageButton.ValidateIsVisible();
        Assert.That(GridRows.Count(), Is.InRange(1, expectedPageSize),
            $"The grid should show between 1 and {expectedPageSize} rows on the first page.");
    }
}
