using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class UploadGoldhenConfigStep : Step
{
    public UploadGoldhenConfigStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading our edited Goldhen plugins.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        
    }
}