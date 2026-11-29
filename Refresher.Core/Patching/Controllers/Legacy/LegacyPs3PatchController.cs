using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Legacy;

namespace Refresher.Core.Patching.Controllers.Legacy;

public class LegacyPs3PatchController() : PipelineController()
{
    public override string Name => "Patch non-LBP game on PS3 (Legacy)";
    public override string ShorthandUrlId => "";

    public override bool UsesPatchwork => false;
    public override TargetPlatform TargetPlatform => TargetPlatform.PS3;

    protected override Type MainPipelineType => typeof(PS3PatchPipeline);
    protected override Type RevertPatchPipelineType => typeof(RevertEbootPatchPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(DownloadGameListPipeline);
}