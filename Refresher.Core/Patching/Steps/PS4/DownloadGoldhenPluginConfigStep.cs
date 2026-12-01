using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class DownloadGoldhenPluginConfigStep : Step
{
    public DownloadGoldhenPluginConfigStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Downloading Goldhen's patches.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        
    }
}