using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.Legacy;

public class OutputElfStep : Step
{
    public OutputElfStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Deploying patched EBOOT.ELF";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? elfOutput = this.UserInputs.OutputElfPath;
        if (string.IsNullOrWhiteSpace(elfOutput))
        {
            return this.Fail("You didn't specify the path where we should save the patched ELF file! \n\nPatch was cancelled.");
        }
        else if (File.Exists(elfOutput) && this.Platform.Ask("The output EBOOT already exists. Would you like to replace it?") == QuestionResult.No)
        {
            this.Platform.InfoPrompt($"The patched ELF file has not been saved.");
            return Task.CompletedTask;
        }

        File.Copy(this.Game.DecryptedEbootPath!, Path.GetFullPath(elfOutput), true);

        this.Platform.InfoPrompt($"The patched ELF file has been saved to the specified destination!");
        return Task.CompletedTask;
    }
}