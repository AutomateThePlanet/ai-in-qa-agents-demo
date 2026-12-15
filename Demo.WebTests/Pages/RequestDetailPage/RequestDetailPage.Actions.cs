using System;
using System.Text.RegularExpressions;
using Bellatrix.Web;

namespace Demo.WebTests.Pages;

// Reached by clicking a request (the URL ends with the request's UUID), so it is created with App.Create, not GoTo.
public partial class RequestDetailPage : WebPage
{
    // Seconds to wait for the form state to take the typed comment before reopening the form once.
    private const int TypedCommentTimeout = 3;

    public override string Url => "http://localhost:5173/request/";

    // The request is fetched asynchronously; wait for the main card before reading it.
    public void WaitForRequestToLoad()
    {
        RequestTitle.ToExists().WaitToBe();
    }

    // The count in the "Comments (N)" heading.
    public int GetCommentCount()
    {
        var match = Regex.Match(CommentsHeading.InnerText, @"Comments \((\d+)\)");
        return match.Success
            ? int.Parse(match.Groups[1].Value)
            : throw new InvalidOperationException($"Unexpected comments heading: '{CommentsHeading.InnerText}'");
    }

    // After the post the page refetches the request: it swaps the whole detail view for a loading spinner and
    // renders it again, so every element found before is stale or briefly gone. ToHasInnerText looks the heading
    // up again on every poll (ignoring missing and stale elements), and the new count only appears once the view
    // is rendered again, so the elements read after this wait are the final ones.
    public void AddComment(string text)
    {
        var countBefore = GetCommentCount();

        TypeComment(text);
        SubmitCommentButton.ToBeClickable().WaitToBe();
        SubmitCommentButton.Click();

        CommentsHeading.ToHasInnerText($"Comments ({countBefore + 1})").WaitToBe();
    }

    // Goes back to the My Requests grid.
    public void BackToList()
    {
        BackButton.Click();
        App.Navigation.WaitForPartialUrl("/citizen/requests");
    }

    // The counter under the field ("51/1000 characters") is rendered from the form state, not from the DOM value,
    // so it shows the typed length only once the app has taken the text. In some runs the app drops the typing:
    // the textarea stays focused and empty and the send button stays disabled. Closing and reopening the form
    // mounts a fresh field, so the text is typed once more; a second failure fails the test.
    private void TypeComment(string text)
    {
        var expectedCounter = $"{text.Length}/1000 characters";

        OpenCommentFormAndType(text);
        try
        {
            CommentCharacterCounter.ToHasInnerText(expectedCounter, TypedCommentTimeout).WaitToBe();
            return;
        }
        catch (TimeoutException)
        {
            Console.WriteLine($"The comment form did not take the typed text (counter: '{CommentCharacterCounter.InnerText}'); reopening the form.");
        }

        CancelCommentButton.Click();
        CommentForm.ToNotExists().WaitToBe();

        OpenCommentFormAndType(text);
        CommentCharacterCounter.ToHasInnerText(expectedCounter).WaitToBe();
    }

    private void OpenCommentFormAndType(string text)
    {
        AddCommentButton.Click();
        CommentForm.ToBeVisible().WaitToBe();
        CommentTextArea.SetText(text);
    }
}
