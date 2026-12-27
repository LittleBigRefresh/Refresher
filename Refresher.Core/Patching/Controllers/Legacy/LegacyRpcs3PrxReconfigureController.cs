using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Legacy;
using Refresher.Core.Verification;

namespace Refresher.Core.Patching.Controllers.Legacy;

public class LegacyRpcs3PrxReconfigureController() : PipelineController()
{
    public override string Name => "Reconfigure patches for LBP1/2/3 on RPCS3 with PRX (Legacy, Advanced)";
    public override string ShorthandUrlId => "rpcs3";
    public override string[] GameNameWhitelist => GameNames.LBPWhitelist;

    public override bool UsesPatchwork => true;
    public override TargetPlatform TargetPlatform => TargetPlatform.RPCS3;

    // This controller doesn't revert Eboots, and also doesn't show game metadata
    protected override Type MainPipelineType => typeof(LegacyRpcs3PrxConfigPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(TestAccessorPipeline);
}