using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class ValidateBluesphereInputsStep : Step
{
    public ValidateBluesphereInputsStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Validating your inputs";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        
    }
}