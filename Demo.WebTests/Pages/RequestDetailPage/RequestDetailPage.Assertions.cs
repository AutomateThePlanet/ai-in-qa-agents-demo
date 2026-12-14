using System;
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

    private static void AssertNotBlank(Div component, string name)
    {
        var text = component.InnerText?.Trim();
        Assert.That(string.IsNullOrEmpty(text) || text.Equals("Not specified", StringComparison.Ordinal), Is.False,
            $"The {name} is empty or 'Not specified'.");
    }
}
