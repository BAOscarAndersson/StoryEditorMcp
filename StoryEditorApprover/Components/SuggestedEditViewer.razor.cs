using Microsoft.AspNetCore.Components;
using StoryEditorLibrary;

namespace StoryEditorApprover.Components;

public partial class SuggestedEditViewer
{
    [Parameter]
    public SuggestedEdit? Edit { get; set; }

    [Parameter]
    public EventCallback<SuggestedEdit> OnApprove { get; set; }

    [Parameter]
    public EventCallback<SuggestedEdit> OnReject { get; set; }
}
