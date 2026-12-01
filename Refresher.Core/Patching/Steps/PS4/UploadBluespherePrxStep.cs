using System.Reflection;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.PS4;

public class UploadBluespherePrxStep : Step
{
    public UploadBluespherePrxStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading Bluesphere's LBP3Plugin.prx module";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PatchAccessor.Try(this, () =>
        {
            const string prxName = "LBP3Plugin.prx";

            this.Pipeline.Accessor!.CreateDirectoryIfNotExists(PS4PatchAccessor.RemoteBluespherePrxPath);

            if (this.Pipeline.Accessor!.FileExists(PS4PatchAccessor.RemoteBluespherePrxPath))
                this.Pipeline.Accessor!.RemoveFile(PS4PatchAccessor.RemoteBluespherePrxPath);
            
            this.Progress = 0.5f;

            const string question = "Found custom LBP3Plugin.prx next to exe file, upload that instead?";

            if (File.Exists(prxName) && this.Platform.Ask(question) == QuestionResult.Yes)
            {
                this.Pipeline.Accessor.UploadFile(prxName, PS4PatchAccessor.RemoteBluespherePrxPath);
            }
            else
            {
                using Stream writeStream = this.Pipeline.Accessor.OpenWrite(PS4PatchAccessor.RemoteBluespherePrxPath);
                using Stream? readStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(prxName);

                if (readStream == null)
                {
                    this.Fail($"The PRX file for {this.Pipeline.Accessor.GetType().Name} is missing from this build! " +
                                    $"Please tell a developer on Discord/GitHub! \n\nPatch was cancelled.");
                    
                    return;
                    
                }

                readStream.CopyTo(writeStream);
                writeStream.Flush();
            }
        });

        return Task.CompletedTask;
    }
}