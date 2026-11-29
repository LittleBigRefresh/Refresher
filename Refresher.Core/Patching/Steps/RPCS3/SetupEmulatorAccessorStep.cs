using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.RPCS3;

public class SetupEmulatorAccessorStep : Step
{
    public SetupEmulatorAccessorStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Preparing to access files inside your RPCS3 installation";
    public override float Progress { get; protected set; }

    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? devHdd0Path = this.UserInputs.Rpcs3DevHdd0Path;
        if (string.IsNullOrWhiteSpace(devHdd0Path))
        {
            return this.Fail("You didn't specify your RPCS3 installation's dev_hdd0 folder path! Patching cannot continue.");
        }

        // https://littlebigrefresh.sentry.io/issues/6636592943
        if (devHdd0Path.StartsWith("search-ms:"))
            return this.Fail(
                "The path you entered is a Windows search link. " +
                "Please use the real file path. " +
                "(it usually starts with C:\\ or some other drive letter)");
        
        RefresherState.Logger.LogDebug(LogType.RPCS3, $"Using RPCS3 path {devHdd0Path}");
        this.Pipeline.Accessor = new EmulatorPatchAccessor(devHdd0Path);

        return Task.CompletedTask;
    }
}