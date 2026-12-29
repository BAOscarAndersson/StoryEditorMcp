using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class ChapterViewer
{
    [Parameter] public List<ChapterContent> Content { get; set; } = [];
    [Parameter] public EventCallback OnApprove { get; set; }
    [Parameter] public EventCallback OnReject { get; set; }
    private SuggestedEdit? CurrentEdit;
    private string CurrentEditId = "";
    private bool IsOpened;

    private async Task HandleClicked(SuggestedEdit suggestedEdit)
    {
        string id = suggestedEdit.Id;
        if (id != "")
        {
            IsOpened = !IsOpened;
            if (IsOpened)
            {
                CurrentEditId = id;
                CurrentEdit = suggestedEdit;
            }
        }
    }

    protected override void OnInitialized()
    {
    }
}
