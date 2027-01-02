using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ReviewComponent
{
    [Parameter] public Chapter? Chapter { get; set; }
    [Parameter] public EventCallback<SuggestedEdit> OnApprove { get; set; }
    [Parameter] public EventCallback<SuggestedEdit> OnReject { get; set; }

    int currentEditIndex = 0;

    protected override void OnInitialized()
    {
    }

    SuggestedEdit? CurrentEdit()
    {
        if (Chapter is Chapter c && 
            c.Edits.Length > 0 
            && currentEditIndex < c.Edits.Length)
            return c.Edits[currentEditIndex];
        else
            return null;
    }

    void GoPrevious()
    {
        currentEditIndex--;

        ClampCurrentIndex();
    }

    void GoNext()
    {
        currentEditIndex++;

        ClampCurrentIndex();
    }

    void ClampCurrentIndex()
    {
        if (currentEditIndex < 0)
            currentEditIndex = 0;

        if (currentEditIndex >= Chapter?.Edits.Length)
            currentEditIndex = Chapter.Edits.Length - 1;
    }

    async Task HandleKeyDown(KeyboardEventArgs e)
    {
        if (e.Key == "ArrowLeft")
            GoPrevious();
        else if (e.Key == "ArrowRight")
            GoNext();
    }
}
