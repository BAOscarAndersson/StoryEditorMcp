using StoryEditorLibrary;

namespace StoryEditorApprover;

public static class ServiceExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddStoryTools(IConfiguration configuration)
        {
            string path = configuration["storyPath"]
                ?? throw new Exception("Need the path for the story.");
            StoryTools st = new(path);
            services.AddSingleton(x => st);
            services.AddSingleton(x => new ChapterWatcher(st));

            return services;
        }
    }
}
