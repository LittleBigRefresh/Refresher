using Refresher.Core.Patching.Steps.Common;
using Refresher.Core.Patching.Steps.PS4;

namespace Refresher.Core.Patching.Pipelines.Lbp;

public class Lbp3PS4BluespherePatchPipeline : Pipeline
{
    public override string Name => "Patch LBP3 on PS4 with Bluesphere";
    public override bool NeedsAccessor => true;

    protected override List<Type> StepTypes =>
    [
        // Downloading stage
        typeof(ValidateBluesphereInputsStep),
        typeof(DownloadBluesphereConfigStep),
        typeof(DownloadGoldhenPluginConfigStep),

        // Editing stage
        typeof(AddBluespherePrxToPluginsStep),
        typeof(AddInputsToBluesphereConfigStep),

        // Uploading stage
        typeof(UploadBluesphereTokenStep),
        typeof(UploadBluesphereConfigStep),
        typeof(UploadBluespherePrxStep),
        typeof(UploadGoldhenPluginConfigStep),

        // Last things post-patch
        typeof(ShowPatchSuccessfulMessage),
        typeof(AskUserToRegisterStep),
    ];
}