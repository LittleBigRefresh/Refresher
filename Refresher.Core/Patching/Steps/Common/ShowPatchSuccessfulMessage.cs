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
        this.Platform.InfoPrompt($"Operation '{this.Pipeline.Name}' was successful!");
        return Task.CompletedTask;
    }
}