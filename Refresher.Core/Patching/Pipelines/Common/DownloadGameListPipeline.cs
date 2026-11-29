using Refresher.Core.Patching.Steps.Common;

namespace Refresher.Core.Patching.Pipelines.Common;

public class DownloadGameListPipeline : Pipeline
{
    public override string Name => "Downloading your Game list";
    public override bool NeedsAccessor => true;

    protected override List<Type> StepTypes =>
    [
        // Accessor setup step will be added here automatically, so we'll test connection using it,
        // and then we'll download the game list.
        typeof(DownloadGameListStep),
    ];

    public override string GetStateText()
    {
        return this.State switch
        {
            PipelineState.NotStarted => "Connect",
            PipelineState.Running => "Connecting... (click to cancel)",
            PipelineState.Finished => $"Connected!",
            PipelineState.Cancelled => "Connect",
            PipelineState.Error => "Retry (connection failed)",
            _ => "Connect",
        };
    }
}