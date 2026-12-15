using Bellatrix.Web;

namespace Demo.WebTests.Pages;

public partial class NewRequestPage
{
    private const string Wizard = "[data-testid='cs-new-request-wizard']";

    public Div PageContainer =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-page']");

    public Div Step1BasicInformation =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-step-1']");

    public Div Step2Location =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-step-2']");

    public Div Step3Contact =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-step-3']");

    public Div Step4AdditionalDetails =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-step-4']");

    public Div Step5Review =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-step-5']");

    // Step 1: Basic Information
    public TextField TitleInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-title'] input");

    // MUI multiline renders a second, hidden textarea for auto-sizing; skip it.
    public TextArea DescriptionTextArea =>
        App.Components.CreateByCss<TextArea>("[data-testid='cs-new-request-description'] textarea:not([aria-hidden='true'])");

    // The MUI Select trigger; it opens on mousedown, not on click (see OpenCategoryMenu).
    public Div CategoryCombobox =>
        App.Components.CreateByCss<Div>("[data-testid='cs-new-request-category'] [role='combobox']");

    public Button CategoryOption(string value) =>
        App.Components.CreateByCss<Button>($"ul[role='listbox'] li[role='option'][data-value='{value}']");

    public RadioButton PriorityRadio(string value) =>
        App.Components.CreateByCss<RadioButton>($"[data-testid='cs-new-request-priority'] input[value='{value}']");

    // Step 2: Location Details
    public TextField StreetAddressInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-street-address'] input");

    public TextField CityInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-city'] input");

    public TextField PostalCodeInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-postal-code'] input");

    // Single-line, despite the up-to-500-character limit.
    public TextField LocationDescriptionInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-location-text'] input");

    // Step 3: Contact Information
    public TextField EmailInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-email'] input");

    public TextField PhoneInput =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-phone'] input");

    // Hidden native input that holds the selected contact method (EMAIL by default).
    public TextField ContactMethodValue =>
        App.Components.CreateByCss<TextField>("[data-testid='cs-new-request-contact-method'] input");

    // Step 4: Additional Details
    public CheckBox AgreeTermsCheckBox =>
        App.Components.CreateByCss<CheckBox>("[data-testid='cs-new-request-agree-terms'] input");

    // Wizard navigation
    public Button NextButton =>
        App.Components.CreateByCss<Button>($"{Wizard} [data-testid='cs-new-request-wizard-next']");

    public Button SubmitButton =>
        App.Components.CreateByCss<Button>($"{Wizard} [data-testid='cs-new-request-wizard-submit']");

    public Div SubmitSuccessAlert =>
        App.Components.CreateByCss<Div>("[data-testid='cs-form-submit-success']");
}
