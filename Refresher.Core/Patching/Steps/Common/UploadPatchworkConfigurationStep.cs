using System.Text;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.Common;

public class UploadPatchworkConfigurationStep : Step
{
    public UploadPatchworkConfigurationStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading Patchwork config files";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken ct = default)
    {
        string? url = this.UserInputs.EnteredServerUrl;
        if (string.IsNullOrWhiteSpace(url))
        {
            return this.Fail("You didn't specify the server URL to patch to! Patching cannot continue.");
        }

        this.Pipeline.Accessor!.CreateDirectoryIfNotExists("plugins/");
        this.Pipeline.Accessor!.CreateDirectoryIfNotExists("plugins/patchwork/");
        
        string? lobbyPassword = this.UserInputs.EnteredJoinKey;
        if (string.IsNullOrWhiteSpace(lobbyPassword))
            lobbyPassword = null;
        
        this.UploadConfigValue("patchwork_lobby_password.txt", lobbyPassword, ct);
        this.Progress = 0.33f;
        
        this.UploadConfigValue("patchwork_url.txt", url, ct);
        this.Progress = 0.66f;
        
        string? customDigest = this.Pipeline.AutoDiscover?.UsesCustomDigestKey ?? false
            ? "CustomServerDigest"
            : null;
        
        this.UploadConfigValue("patchwork_digest.txt", customDigest, ct);
        
        this.Progress = 1f;

        return Task.CompletedTask;
    }

    private void UploadConfigValue(string filename, string? value, CancellationToken ct = default)
    {
        PatchAccessor.Try(this, () =>
        {
            string configPath = "plugins/patchwork/" + filename;
            
            if (this.Pipeline.Accessor!.FileExists(configPath))
                this.Pipeline.Accessor.RemoveFile(configPath);

            if (value == null)
                return;

            using Stream writeStream = this.Pipeline.Accessor.OpenWrite(configPath);
            using Stream readStream = new MemoryStream(Encoding.UTF8.GetBytes(value));

            readStream.CopyToAsync(writeStream, ct);
            writeStream.FlushAsync(ct);
        });
    }
}