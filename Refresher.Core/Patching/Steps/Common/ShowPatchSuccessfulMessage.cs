using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.Common;

public class ShowPatchSuccessfulMessage : Step
{
    public ShowPatchSuccessfulMessage(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Notifying you about patch success";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        GameInformation? game = this.Pipeline.GameInformation;

        // If we have a game set, then we have patched it, so explicitly announce that we have patched this game
        string message = game == null 
            ? $"Operation '{this.Pipeline.Name}' was successful!"
            : $"Operation '{this.Pipeline.Name}' was successful: Successfully patched '{game.Name ?? game.TitleId}'!";
        
        this.Platform.InfoPrompt(message);
        return Task.CompletedTask;
    }
}