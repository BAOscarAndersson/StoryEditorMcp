using Microsoft.Net.Http.Headers;
using StoryEditorMcp;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddCommandLine(args);

builder.Logging.ClearProviders();
builder.Logging.AddConsole().AddSimpleConsole(x => x.TimestampFormat = "[HH:mm:ss] ");


builder.Services.AddStoryTools(builder.Configuration);
builder.Services.AddAgentApiHttpClient(builder.Configuration);
builder.Services.AddMcpTools();
builder.Services.AddSingleton<AgentChannel>();
builder.Services.AddSingleton<WorkRegistry>();
builder.Services.AddHostedService<AgentCaller>();

WebApplication app = builder.Build();

app.MapMcp();

app.Run();
