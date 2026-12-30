using StoryEditorLibrary;
using StoryEditorMcp.Tools;
using System.Net.Http.Headers;

namespace StoryEditorMcp;

public static class ServiceExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddAgentApiHttpClient(IConfiguration configuration)
        {
            string agentApiUri = configuration["agentApiUri"]
                ?? throw new Exception("Need the uri for the lm studio api.");

            string token = configuration["agentApiToken"]
                ?? throw new Exception("AgentApiToken is missing in configuration.");

            services.AddHttpClient("AgentApi", client =>
            {
                client.BaseAddress = new Uri(agentApiUri);

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));

                client.Timeout = TimeSpan.FromMinutes(31);
            });

            return services;
        }

        public IServiceCollection AddStoryTools(IConfiguration configuration)
        {
            string path = configuration["storyPath"]
                ?? throw new Exception("Need the path for the story.");

            services.AddSingleton(x => new StoryTools(path));

            return services;
        }

        public IServiceCollection AddMcpTools()
        {
            services
                .AddMcpServer()
                .WithHttpTransport(options =>
                {
                    options.Stateless = true;
                })
                .WithTools<McpApplyEdit>()
                .WithTools<McpStoryTools>()
                .WithTools<McpStartLlm>();

            return services;
        }
    }
}
