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
        if (Chapter is null || Chapter.Edits.Length == 0 || currentEditIndex > Chapter.Edits.Length)
            return null;
        else
            return CurrentEdit(currentEditIndex);
    }

    SuggestedEdit? CurrentEdit(int currentEditIndex)
    {
        return Chapter?.Edits[currentEditIndex];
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
