using System.Text;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;
using Tomlyn;
using System.Text.Json;

namespace Refresher.Core.Patching.Steps.Common;

public class UploadPatchworkConfigurationStep : Step
{
    public UploadPatchworkConfigurationStep(Pipeline pipeline) : base(pipeline)
    {}

    private class PatchworkMainConfigSection
    {
        public string ServerUrl { get; set; } = "";
        public string? DigestKey { get; set; }
        public string? JoinKey { get; set; }
        public bool EnableJoinKey { get; set; } = false;
    }

    // This will have to be updated when we have an update server instance, ideally these will
    // be in some advanced options section in the patcher form, but they should have a default
    private class PatchworkUpdatesConfigSection
    {
        public bool EnableUpdates { get; set; } = false;
        public string? UpdateServerUrl { get; set; }
    }

    private class PatchworkConfig 
    {
        public PatchworkMainConfigSection Patchwork { get; set; } = new();
        public PatchworkUpdatesConfigSection Updates { get; set; } = new();
    }

    public override string Name { get; } = "Uploading Patchwork config files";
    public override float Progress { get; protected set; }

    private readonly PatchworkConfig _config = new();
    
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? url = this.UserInputs.EnteredServerUrl;
        if (string.IsNullOrWhiteSpace(url))
            return this.Fail("You didn't specify the server URL to patch to! \n\nPatch was cancelled.");

        _config.Patchwork.ServerUrl = url;
        _config.Patchwork.DigestKey = this.Pipeline.AutoDiscover?.UsesCustomDigestKey ?? false
            ? "CustomServerDigest"
            : null;
        _config.Patchwork.EnableJoinKey = this.UserInputs.EnableJoinKey;
        _config.Patchwork.JoinKey = this.UserInputs.EnteredJoinKey;

        // TODO: Set update options from user input

        this.Progress = 0.5f;

        this.UploadPatchworkConfig();
        
        this.Progress = 1.0f;

        return Task.CompletedTask;
    }

    private void UploadPatchworkConfig()
    {
        this.Pipeline.Accessor!.CreateDirectoryIfNotExists("plugins/");
        this.Pipeline.Accessor!.CreateDirectoryIfNotExists("plugins/patchwork/");

        PatchAccessor.Try(this, () => {
            string configPath = "plugins/patchwork/patchwork.toml";
            if (this.Pipeline.Accessor!.FileExists(configPath))
                this.Pipeline.Accessor.RemoveFile(configPath);

            TomlSerializerOptions options = new() {
                PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
            };
            string config = TomlSerializer.Serialize(_config, options);

            using Stream writeStream = this.Pipeline.Accessor.OpenWrite(configPath);
            using Stream readStream = new MemoryStream(Encoding.UTF8.GetBytes(config));

            readStream.CopyTo(writeStream);
            writeStream.Flush();
        });
    }
}