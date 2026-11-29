using Refresher.Core.Patching.Pipelines.Common;
using Refresher.Core.Patching.Pipelines.Legacy;

namespace Refresher.Core.Patching.Controllers.Legacy;

public class ElfToElfPatchController() : PipelineController()
{
    public override string Name => ".elf -> .elf Patch (Legacy, Advanced)";
    public override string ShorthandUrlId => "";

    public override bool UsesPatchwork => false;
    public override Type MainPipelineType => typeof(ElfToElfPatchPipeline);
    public override Type RevertPatchPipelineType => typeof(RevertEbootPatchPipeline);
    public override Type AutoDiscoverPipelineType => typeof(AutoDiscoverPipeline);
    public override Type DownloadGameDataPipelineType => typeof(DownloadGameListPipeline);
}