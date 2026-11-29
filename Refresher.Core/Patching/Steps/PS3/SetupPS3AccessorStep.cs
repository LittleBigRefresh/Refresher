using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS3;

public class SetupPS3AccessorStep : Step
{
    public SetupPS3AccessorStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Preparing to access files on your PS3";
    public override float Progress { get; protected set; }

    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? remoteIp = this.UserInputs.ConsoleIP;
        if (string.IsNullOrWhiteSpace(remoteIp))
        {
            return this.Fail("Console IP is empty! You must enter your jailbroken PS3's IP address before using this option! Patching cannot continue.");
        }

        RefresherState.Logger.LogDebug(LogType.PS3, $"Using PS3 IP {remoteIp}");
        
        PatchAccessor.Try(this, () =>
        {
            this.Pipeline.Accessor = new ConsolePatchAccessor(remoteIp);
        });

        return Task.CompletedTask;
    }
}