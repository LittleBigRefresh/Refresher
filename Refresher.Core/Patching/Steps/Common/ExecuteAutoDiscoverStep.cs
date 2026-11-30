using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Verification.AutoDiscover;

namespace Refresher.Core.Patching.Steps.Common;

public class ExecuteAutoDiscoverStep : Step
{
    public ExecuteAutoDiscoverStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Downloading server data via AutoDiscover";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? enteredUrl = this.UserInputs.EnteredServerUrl;
        if (string.IsNullOrWhiteSpace(enteredUrl))
            return this.Fail("Can't use AutoDiscover if no server URL was given!");

        AutoDiscoverResponse? autoDiscover = AutoDiscoverClient.InvokeAutoDiscoverAsync(enteredUrl, this.Platform, cancellationToken).Result;
        if (autoDiscover != null)
        {
            this.Pipeline.AutoDiscover = autoDiscover;

            // Just overwrite the entered URL with the AutoDiscover result,
            // at this point we don't care about the original input anymore.
            this.UserInputs.EnteredServerUrl = autoDiscover.Url;
        }
        else
        {
            return this.Fail();
        }
        
        return Task.CompletedTask;
    }
}