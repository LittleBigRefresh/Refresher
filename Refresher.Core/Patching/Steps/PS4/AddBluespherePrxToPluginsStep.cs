using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class AddBluespherePrxToPluginsStep : Step
{
    public AddBluespherePrxToPluginsStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Adding Bluesphere's LBP3Plugin.prx module to Goldhen's patches.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        
    }
}