using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class UploadBluespherePrxStep : Step
{
    public UploadBluespherePrxStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading Bluesphere's LBP3Plugin.prx module";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor!;
    }
}