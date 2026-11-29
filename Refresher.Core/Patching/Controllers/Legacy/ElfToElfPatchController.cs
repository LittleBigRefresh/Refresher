using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Legacy;

namespace Refresher.Core.Patching.Controllers.Legacy;

public class ElfToElfPatchController() : PipelineController()
{
    public override string Name => ".elf -> .elf Patch (Legacy, Advanced)";
    public override string ShorthandUrlId => "";

    public override bool UsesPatchwork => false;
    protected override Type MainPipelineType => typeof(ElfToElfPatchPipeline);
    protected override Type RevertPatchPipelineType => typeof(RevertEbootPatchPipeline);
    protected override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    protected override Type TargetPlatformConnectPipelineType => typeof(DownloadGameListPipeline);
}