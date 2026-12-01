using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class UploadBluesphereTokenStep : Step
{
    public UploadBluesphereTokenStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading your Bluepshere auth token";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        
    }
}