using System.Reflection;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.Common;

public class UploadPatchworkSprxStep : Step
{
    public UploadPatchworkSprxStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading Patchwork module";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PatchAccessor.Try(this, () =>
        {
            const string pluginsFolder = "plugins/";
            const string sprxName = "patchwork.sprx";
            const string sprxNameEmulator = "patchwork-rpcs3.sprx";
            const string sprxPath = pluginsFolder + sprxName;

            this.Pipeline.Accessor!.CreateDirectoryIfNotExists(pluginsFolder);

            if (this.Pipeline.Accessor.FileExists(sprxPath))
                this.Pipeline.Accessor.RemoveFile(sprxPath);
            
            this.Progress = 0.5f;
            
            string localSprxName = this.Pipeline.Accessor is EmulatorPatchAccessor
                ? sprxNameEmulator
                : sprxName;

            const string question = "Found custom patchwork.sprx next to exe file, upload that instead?";

            if (File.Exists(localSprxName) && this.Platform.Ask(question) == QuestionResult.Yes)
            {
                this.Pipeline.Accessor.UploadFile(localSprxName, sprxPath);
            }
            else
            {
                using Stream writeStream = this.Pipeline.Accessor.OpenWrite(sprxPath);
                using Stream? readStream = Assembly.GetExecutingAssembly().GetManifestResourceStream(localSprxName);

                if (readStream == null)
                {
                    this.Fail($"The sprx file for {this.Pipeline.Accessor.GetType().Name} is missing from this build! " +
                                    $"Please tell a developer on Discord/GitHub! \n\nPatch was cancelled.");
                    
                    return;
                    
                }

                readStream.CopyToAsync(writeStream, cancellationToken);
                writeStream.FlushAsync(cancellationToken);
            }
        });

        return Task.CompletedTask;
    }
}