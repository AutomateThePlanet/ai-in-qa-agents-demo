using System;
using System.Globalization;
using System.Linq;
using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class RequestDetailPage
{
    public void AssertOpened()
    {
        AssertLandedOnPage("/request/");
        PageHeading.ValidateInnerTextIs("Request Details");
    }

    public void AssertIdTitleAndDescription(string expectedCode, string expectedTitle)
    {
        RequestCode.ValidateInnerTextIs($"Request ID: {expectedCode}");
        RequestTitle.ValidateInnerTextIs(expectedTitle);
        AssertNotBlank(Description, "description");
    }

    // The grid shows "Medium"/"Submitted"; the chips show "MEDIUM"/"SUBMITTED".
    public void AssertStatusPriorityAndCategory(string expectedPriority, string expectedStatus)
    {
        Assert.That(PriorityChip.InnerText.Trim(), Is.EqualTo(expectedPriority).IgnoreCase, "Priority chip");
        Assert.That(StatusChip.InnerText.Trim(), Is.EqualTo(expectedStatus).IgnoreCase, "Status chip");
        AssertNotBlank(CategoryChip, "category chip");
    }

    public void AssertDatesAndLocation()
    {
        Assert.That(CreatedDate.InnerText.Trim(), Does.Match(@"^Created: \w{3} \d{1,2}, \d{4}"), "Submission date");
        Assert.That(UpdatedDate.InnerText.Trim(), Does.Match(@"^Updated: \w{3} \d{1,2}, \d{4}"), "Last updated timestamp");

        LocationInformationHeading.ValidateIsVisible();
        AssertNotBlank(StreetAddress, "street address");
        AssertNotBlank(City, "city");
        AssertNotBlank(LocationDetails, "location details");
    }

    public void AssertBackToListButtonDisplayed()
    {
        BackButton.ValidateIsVisible();
    }

    // "Display updates immediately": without a reload the count goes up, the form closes and the new comment
    // tops the list (newest first) with the author's name and a timestamp such as "Dec 15, 2026, 2:09:52 AM".
    public void AssertCommentPostedAtTop(string expectedText, string expectedAuthor, int expectedCount)
    {
        CommentsHeading.ValidateInnerTextIs($"Comments ({expectedCount})");

        // The form is removed from the DOM, not hidden: ValidateIsNotVisible would first wait the whole
        // elementToExistTimeout (30 s) for it to exist. ToNotExists returns as soon as it is gone.
        CommentForm.ToNotExists().WaitToBe();

        FirstCommentBody.ValidateInnerTextIs(expectedText);
        FirstCommentAuthor.ValidateInnerTextIs(expectedAuthor);
        var postedAt = ParseCommentTimestamp(FirstCommentTimestamp.InnerText);
        Assert.That(postedAt, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromMinutes(5)),
            "The new comment's timestamp is not the time it was posted.");
    }

    // The list is in time order: each comment is no newer than the one above it.
    public void AssertCommentsInTimeOrderNewestFirst()
    {
        var timestamps = CommentTimestamps.Select(t => ParseCommentTimestamp(t.InnerText)).ToList();
        Assert.That(timestamps, Is.Ordered.Descending,
            $"Comment timestamps are not in time order: {string.Join(", ", timestamps)}");
    }

    // date-fns 'PPpp' in en-US, e.g. "Dec 15, 2026, 2:09:52 AM".
    private static DateTime ParseCommentTimestamp(string text)
    {
        var normalized = text.Replace(' ', ' ').Replace(' ', ' ').Trim();
        Assert.That(DateTime.TryParseExact(normalized, "MMM d, yyyy, h:mm:ss tt", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out var timestamp), Is.True, $"'{normalized}' is not a comment timestamp.");
        return timestamp;
    }

    private static void AssertNotBlank(Div component, string name)
    {
        var text = component.InnerText?.Trim();
        Assert.That(string.IsNullOrEmpty(text) || text.Equals("Not specified", StringComparison.Ordinal), Is.False,
            $"The {name} is empty or 'Not specified'.");
    }
}
