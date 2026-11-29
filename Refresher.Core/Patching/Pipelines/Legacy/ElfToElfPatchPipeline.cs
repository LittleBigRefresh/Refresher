using Refresher.Core.Patching.Steps.Common;
using Refresher.Core.Patching.Steps.Legacy;

namespace Refresher.Core.Patching.Pipelines.Legacy;

public class ElfToElfPatchPipeline : Pipeline
{
    public override string Name => "Patch .elf file";
    
    protected override List<Type> StepTypes =>
    [
        typeof(InputElfStep),

        typeof(PrepareEbootPatcherAndVerifyStep),
        typeof(ApplyPatchToEbootStep),
        
        typeof(OutputElfStep),

        // Last things post-patch
        typeof(ShowPatchSuccessfulMessage),
    ];
}