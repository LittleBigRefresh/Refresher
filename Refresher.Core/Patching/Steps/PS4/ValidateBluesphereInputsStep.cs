using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class ValidateBluesphereInputsStep : Step
{
    public ValidateBluesphereInputsStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Validating your inputs";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (this.Pipeline.Accessor == null || this.Pipeline.Accessor is not PS4PatchAccessor)
        {
            return this.Fail("You're not connected to a PS4! (accessor is null or not PS4)");
        }

        if (string.IsNullOrWhiteSpace(this.UserInputs.BluesphereToken))
        {
            return this.Fail("You didn't specify your Bluesphere token!");
        }

        return Task.CompletedTask;
    }
}