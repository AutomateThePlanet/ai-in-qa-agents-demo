using Bellatrix.Web;
using NUnit.Framework;

namespace Demo.WebTests.Pages;

public partial class NewRequestPage
{
    public void AssertPriorityDefaultsToMedium()
    {
        PriorityRadio("MEDIUM").ValidateIsChecked();
    }

    public void AssertContactMethodDefaultsToEmail()
    {
        Assert.That(ContactMethodValue.WrappedElement.GetAttribute("value"), Is.EqualTo("EMAIL"),
            "Preferred contact method");
    }

    // The Review step lists every section with the values entered in the earlier steps.
    public void AssertReviewSummary(string title, string categoryLabel, string priority, string description,
        string streetAddress, string city, string postalCode, string locationDescription, string email, string phone)
    {
        Step5Review.ValidateInnerTextContains("Review Your Request");

        var summary = Step5Review.InnerText;
        Assert.Multiple(() =>
        {
            Assert.That(summary, Does.Contain("Basic Information"));
            Assert.That(summary, Does.Contain($"Request Title: {title}"));
            Assert.That(summary, Does.Contain($"Category: {categoryLabel}"));
            Assert.That(summary, Does.Contain($"Priority: {priority}"));
            Assert.That(summary, Does.Contain("Location Details"));
            Assert.That(summary, Does.Contain($"Address: {streetAddress}"));
            Assert.That(summary, Does.Contain($"City: {city}"));
            Assert.That(summary, Does.Contain($"Postal Code: {postalCode}"));
            Assert.That(summary, Does.Contain($"Location Description: {locationDescription}"));
            Assert.That(summary, Does.Contain(description));
            Assert.That(summary, Does.Contain("Contact Information"));
            Assert.That(summary, Does.Contain($"Email: {email}"));
            Assert.That(summary, Does.Contain($"Phone: {phone}"));
        });
    }

    public void AssertSubmitSucceeded(bool loadingIndicatorShown)
    {
        Assert.That(loadingIndicatorShown, Is.True, "The Submit button did not show a loading indicator during submission.");
        SubmitSuccessAlert.ValidateInnerTextIs("Your service request has been submitted successfully! Redirecting...");
    }
}
