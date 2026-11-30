using Refresher.Core.Patching.Pipelines;
using SCEToolSharp;

namespace Refresher.Core.Patching.Steps.PS3;

public class EncryptGameEbootStep : Step
{
    public EncryptGameEbootStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Encrypting your patched EBOOT";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (this.Game.ShouldUseNpdrmEncryption ?? this.Game.TitleId.StartsWith('N'))
        {
            RefresherState.Logger.LogDebug(LogType.Crypto, "Will encrypt using Npdrm");
            LibSceToolSharp.SetNpdrmEncryptOptions();
            LibSceToolSharp.SetNpdrmContentId(this.Game.ContentId!);
        }
        else
        {
            RefresherState.Logger.LogDebug(LogType.Crypto, "Will encrypt using Disc");
            LibSceToolSharp.SetDiscEncryptOptions();
        }
        
        string tempFile = this.Game.EncryptedEbootPath = Path.GetTempFileName();
        LibSceToolSharp.Encrypt(this.Game.DecryptedEbootPath!, tempFile);
        
        // HACK: scetool doesn't give us result codes, check if the file has been written to instead
        if (new FileInfo(tempFile).Length == 0)
        {
            return this.Fail("Encryption failed. \n\nPatch was cancelled.");
        }
        
        return Task.CompletedTask;
    }
}