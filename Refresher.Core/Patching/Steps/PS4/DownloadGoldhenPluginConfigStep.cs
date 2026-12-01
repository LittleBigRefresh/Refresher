using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class DownloadGoldhenPluginConfigStep : Step
{
    public DownloadGoldhenPluginConfigStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Downloading Goldhen's plugins.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (this.Pipeline.Accessor == null || this.Pipeline.Accessor is not PS4PatchAccessor)
        {
            return this.Fail("Cannot do this if you're not connected to a PS4! (accessor is null or not PS4)");
        }

        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor;
        accessor.CachedGoldhenPluginConfigPath = accessor.DownloadFile(PS4PatchAccessor.RemoteGoldhenPluginConfigPath);
        return Task.CompletedTask;
    }
}