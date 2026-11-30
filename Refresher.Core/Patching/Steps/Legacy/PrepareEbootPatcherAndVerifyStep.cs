using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Verification;

namespace Refresher.Core.Patching.Steps.Legacy;

public class PrepareEbootPatcherAndVerifyStep : Step
{
    public PrepareEbootPatcherAndVerifyStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Preparing PS3 EBOOT patcher";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? url = this.UserInputs.EnteredServerUrl;
        if (string.IsNullOrWhiteSpace(url))
        {
            return this.Fail("You didn't specify the server URL to patch to! \n\nPatch was cancelled.");
        }

        EbootPatcher patcher = new(File.Open(this.Game.DecryptedEbootPath!, FileMode.Open, FileAccess.ReadWrite));

        this.Pipeline.Patcher = patcher;

        List<Message> messages = patcher.Verify(url, true); // TODO: handle autodiscover in pipelines
        foreach (Message message in messages)
        {
            RefresherState.Logger.LogInfo(LogType.Patcher, message.ToString());
        }

        if (messages.Any(m => m.Level == MessageLevel.Error))
        {
            return this.Fail("There were errors while verifying the patch details against the EBOOT. Check the log for more information.\n\nPatch was cancelled.");
        }
        
        return Task.CompletedTask;
    }
}