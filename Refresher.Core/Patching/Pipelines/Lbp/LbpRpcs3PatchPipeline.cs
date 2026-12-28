using Refresher.Core.Patching.Steps.Common;
using Refresher.Core.Patching.Steps.RPCS3;

namespace Refresher.Core.Patching.Pipelines.Lbp;
public class LbpRpcs3PatchPipeline : Pipeline
{
    public override string Name => "Patch LBP1/2/3 on RPCS3";
    public override bool NeedsAccessor => true;

    protected override List<Type> StepTypes =>
    [
        // Get required files
        //typeof(UpdatePatchworkFilesStep), // TODO: Finish update server features

        // Generate and install RPCS3 patch
        typeof(InstallRPCS3PatchFilesStep),

        // Revert EBOOTs using legacy patches to fix PPU hash differences
        typeof(RevertAllEbootsFromBackupsStep),

        // Last things post-patch
        typeof(ShowPatchSuccessfulMessage),
        typeof(AskUserToRegisterStep),
    ];
}