using Microsoft.FluentUI.AspNetCore.Components;
using R3;
using StoryEditorApprover;
using StoryEditorApprover.Components;

WebApplicationBuilder? builder = WebApplication.CreateBuilder(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole().AddSimpleConsole(x => x.TimestampFormat = "[HH:mm:ss] ");

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddFluentUIComponents();

builder.Services.AddBlazorR3();

builder.Services.AddStoryTools(builder.Configuration);

WebApplication? app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Use(async (context, next) =>
{
    if (context.Request.Path == "/")
    {
        context.Response.Redirect("/chapters");
        return;
    }

    await next();
});

app.Run();
