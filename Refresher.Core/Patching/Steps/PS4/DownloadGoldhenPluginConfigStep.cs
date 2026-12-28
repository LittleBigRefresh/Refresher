using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class DownloadGoldhenPluginConfigStep : Step
{
    public DownloadGoldhenPluginConfigStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Downloading Goldhen's plugins.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor!;
        accessor.CachedGoldhenPluginConfigPath = accessor.DownloadFile(PS4PatchAccessor.RemoteGoldhenPluginConfigPath);
        return Task.CompletedTask;
    }
}