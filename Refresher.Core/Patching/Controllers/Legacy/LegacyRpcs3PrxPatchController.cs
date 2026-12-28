using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Legacy;
using Refresher.Core.Verification;

namespace Refresher.Core.Patching.Controllers.Legacy;

public class LegacyRpcs3PrxPatchController() : PipelineController()
{
    public override string Name => "Patch LBP1/2/3 on RPCS3 with PRX (Legacy, Advanced)";
    public override string ShorthandUrlId => "rpcs3";
    public override string[] GameNameWhitelist => GameNames.LBPWhitelist;

    public override bool UsesPatchwork => true;
    public override TargetPlatform TargetPlatform => TargetPlatform.RPCS3;

    protected override Type MainPipelineType => typeof(LegacyRpcs3PrxPatchPipeline);
    protected override Type RevertPatchPipelineType => typeof(RevertEbootPatchPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(DownloadGameListPipeline);
}