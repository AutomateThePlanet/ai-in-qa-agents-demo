using System;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class NewRequestPage : WebPage
{
    public override string Url => "http://localhost:5173/citizen/requests/new";

    public override void Open()
    {
        App.Navigation.Navigate(new Uri(Url));
        App.Browser.WaitUntilReady();
        Step1BasicInformation.ToExists().WaitToBe();
    }

    public void FillBasicInformation(string title, string description, string categoryValue, string priority)
    {
        SetReactValue(TitleInput, title);
        SetReactValue(DescriptionTextArea, description);

        OpenCategoryMenu();
        CategoryOption(categoryValue).Click();

        PriorityRadio(priority).Click();
    }

    public void GoToNextStep(Div expectedStep)
    {
        NextButton.Click();
        expectedStep.ToExists().WaitToBe();
    }

    public void FillLocation(string streetAddress, string city, string postalCode, string locationDescription)
    {
        SetReactValue(StreetAddressInput, streetAddress);
        SetReactValue(CityInput, city);
        SetReactValue(PostalCodeInput, postalCode);
        SetReactValue(LocationDescriptionInput, locationDescription);
    }

    public void FillContact(string email, string phone)
    {
        SetReactValue(EmailInput, email);
        SetReactValue(PhoneInput, phone);
    }

    public void AgreeToTerms()
    {
        AgreeTermsCheckBox.Check();
    }

    // Clicks Submit and reports whether the submit button showed its loading spinner. The submission is fast,
    // so a MutationObserver records the spinner the moment React renders it instead of polling for it afterwards.
    public bool SubmitAndWatchForLoadingIndicator()
    {
        App.JavaScript.Execute(
            "window.__csSubmitSpinnerSeen = false; var b = arguments[0];" +
            "new MutationObserver(function () { if (b.querySelector('.MuiCircularProgress-root')) { window.__csSubmitSpinnerSeen = true; } })" +
            ".observe(b, { childList: true, subtree: true, attributes: true });",
            SubmitButton.WrappedElement);

        SubmitButton.Click();
        SubmitSuccessAlert.ToExists().WaitToBe();

        // Read the flag before the app's 2-second redirect to /citizen/requests reloads the page.
        return Convert.ToBoolean(App.JavaScript.Execute("return window.__csSubmitSpinnerSeen === true;"));
    }

    // After a successful submit the app redirects to My Requests (window.location) after 2 seconds.
    public void WaitForRedirectToMyRequests()
    {
        PageContainer.ToNotExists().WaitToBe();
        App.Navigation.WaitForPartialUrl("/citizen/requests");
    }

    // MUI Select opens on mousedown; BELLATRIX's Click is a JavaScript click() that never fires mousedown.
    private void OpenCategoryMenu()
    {
        App.JavaScript.Execute(
            "arguments[0].dispatchEvent(new MouseEvent('mousedown', { bubbles: true, button: 0 }));",
            CategoryCombobox.WrappedElement);
    }

    // The form's inputs are React-controlled. Sets the value through the prototype's native setter (so React's value
    // tracker sees the change) and raises a bubbling input event, the same way BELLATRIX's SetValue does.
    // Validated live: keystrokes sent to these inputs through the bellatrix web CLI did not reach the form.
    private void SetReactValue(Component component, string value)
    {
        App.JavaScript.Execute(
            "var d = Object.getOwnPropertyDescriptor(Object.getPrototypeOf(arguments[0]), 'value');" +
            "d.set.call(arguments[0], arguments[1]);" +
            "arguments[0].dispatchEvent(new Event('input', { bubbles: true }));",
            component.WrappedElement,
            value);
    }
}
