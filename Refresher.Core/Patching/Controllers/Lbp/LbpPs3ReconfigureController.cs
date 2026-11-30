using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Lbp;
using Refresher.Core.Verification;

namespace Refresher.Core.Patching.Controllers.Lbp;

public class LbpPs3ReconfigureController() : PipelineController()
{
    public override string Name => "Reconfigure existing patches for LBP1/2/3 on PS3";
    public override string ShorthandUrlId => "ps3";
    public override string[] GameNameWhitelist => GameNames.LBPWhitelist;

    public override bool UsesPatchwork => true;
    public override TargetPlatform TargetPlatform => TargetPlatform.PS3;

    // This controller doesn't revert Eboots, and also doesn't show game metadata
    protected override Type MainPipelineType => typeof(PatchworkPS3ConfigPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(TestAccessorPipeline);
}