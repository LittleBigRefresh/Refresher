using Refresher.Core.Patching.Pipelines;
using SPRXPatcher.Elf;

namespace Refresher.Core.Patching.Steps.Common;

public class ApplySprxPatchToEbootStep : Step
{
    public ApplySprxPatchToEbootStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Hooking Patchwork to your EBOOT";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? decryptedEbootPath = this.Game?.DecryptedEbootPath;
        if (decryptedEbootPath == null)
            throw new InvalidOperationException("We haven't decrypted the eboot yet");

        FileStream stream = File.OpenRead(decryptedEbootPath);
        ElfFile elf = new(stream);
        // dispose early to avoid errors while writing in-place
        // above ctor consumes whole stream without reading again
        stream.Dispose();
        
        this.Progress = 0.5f;
        
        elf.SprxPath = "/dev_hdd0/plugins/patchwork.sprx";

        // writing requires read permissions for PPU hash calculation
        using FileStream writeStream = File.Open(decryptedEbootPath, FileMode.Open, FileAccess.ReadWrite);
        elf.Write(writeStream);

        return Task.CompletedTask;
    }
}