namespace Refresher.Core.Patching.Pipelines.Common;

public class TestAccessorPipeline : Pipeline
{
    public override string Name => "Test platform connection";
    public override bool NeedsAccessor => true;

    protected override List<Type> StepTypes =>
    [
        // Accessor setup step will be added here automatically, and that's all we need to
        // just test connection.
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