using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.Legacy;

public class ApplyPatchToEbootStep : Step
{
    public ApplyPatchToEbootStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Writing server data into your EBOOT";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? url = this.UserInputs.EnteredServerUrl;
        if (string.IsNullOrWhiteSpace(url))
        {
            return this.Fail("Server URL was not entered! You must enter it before using this option. \n\nPatch was cancelled.");
        }

        this.Pipeline.Patcher!.Patch(url, this.AutoDiscover?.UsesCustomDigestKey ?? false);
        return Task.CompletedTask;
    }
}