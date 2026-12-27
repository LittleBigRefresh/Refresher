using Refresher.Core.Patching.Steps.Common;
using Refresher.Core.Patching.Steps.PS3;

namespace Refresher.Core.Patching.Pipelines.Lbp;

public class LbpPS3PatchPipeline : Pipeline
{
    public override string Name => "Patch LBP1/2/3 on PS3";
    public override bool NeedsAccessor => true;

    protected override List<Type> StepTypes =>
    [
        // Info gathering stage
        typeof(ValidateGameStep),
        typeof(DownloadParamSfoStep),
        typeof(DownloadGameEbootStep),
        typeof(ReadEbootContentIdStep),
        typeof(DownloadGameLicenseStep),
        typeof(GetConsoleIdpsStep),
        //typeof(UpdatePatchworkFilesStep), // TODO: Finish update server features
        
        // Decryption and patch stage
        typeof(PrepareSceToolStep),
        typeof(DecryptGameEbootStep),
        typeof(ApplySprxPatchToEbootStep),
        
        // Encryption and upload stage
        typeof(EncryptGameEbootStep),
        typeof(BackupGameEbootBeforeReplaceStep),
        typeof(UploadPatchworkSprxStep),
        typeof(UploadPatchworkConfigurationStep),
        typeof(UploadGameEbootStep),

        // Last things post-patch
        typeof(ShowPatchSuccessfulMessage),
        typeof(AskUserToRegisterStep),
    ];
}