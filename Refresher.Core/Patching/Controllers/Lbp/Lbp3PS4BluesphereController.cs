using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Lbp;

namespace Refresher.Core.Patching.Controllers.Lbp;

public class Lbp3PS4BluesphereController() : PipelineController()
{
    public override string Name => "Patch or reconfigure LBP3 PS4 Bluesphere patch";
    public override string ShorthandUrlId => "ps4";
    // No need for whitelist, we don't allow the user to select a specific game here

    public override bool UsesPatchwork => true;
    public override TargetPlatform TargetPlatform => TargetPlatform.PS4;

    protected override Type MainPipelineType => typeof(Lbp3PS4BluespherePatchPipeline);
    // protected override Type RevertPatchPipelineType => typeof(TODO);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(TestAccessorPipeline);
}