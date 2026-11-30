using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Lbp;
using Refresher.Core.Verification;

namespace Refresher.Core.Patching.Controllers.Lbp;

public class LbpRpcs3PatchController() : PipelineController()
{
    public override string Name => "Patch unpatched LBP1/2/3 on RPCS3";
    public override string ShorthandUrlId => "rpcs3";
    public override string[] GameNameWhitelist => GameNames.LBPWhitelist;

    public override bool UsesPatchwork => true;
    public override TargetPlatform TargetPlatform => TargetPlatform.RPCS3;

    protected override Type MainPipelineType => typeof(LbpRPCS3PatchPipeline);
    protected override Type RevertPatchPipelineType => typeof(RevertEbootPatchPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(DownloadGameListPipeline);
}