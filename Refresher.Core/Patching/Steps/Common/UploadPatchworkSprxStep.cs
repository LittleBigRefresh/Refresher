using System.Reflection;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;
using Refresher.Core.Storage;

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
            const string sprxName = "patchwork-signed.sprx";
            const string sprxNameEmulator = "patchwork-fake-signed.sprx"; // TODO: Update server doesn't currently distribute this
            const string sprxPath = pluginsFolder + "patchwork.sprx";

            string localSprxName;
            string updatedSprxPath;
            string resourceSprxPath = "Refresher.Core.Resources";

            this.Pipeline.Accessor!.CreateDirectoryIfNotExists(pluginsFolder);

            if (this.Pipeline.Accessor.FileExists(sprxPath))
                this.Pipeline.Accessor.RemoveFile(sprxPath);

            this.Progress = 0.5f;

            if (this.Pipeline.Accessor is EmulatorPatchAccessor)
            {
                localSprxName = sprxNameEmulator;
                updatedSprxPath = PatchworkStorage.PatchworkRPCS3Path;
                resourceSprxPath = $"{resourceSprxPath}.rpcs3";
            }
            else
            {
                localSprxName = sprxName;
                updatedSprxPath = PatchworkStorage.PatchworkPS3Path;
                resourceSprxPath = $"{resourceSprxPath}.ps3";
            }

            const string question = "Found custom patchwork.sprx next to exe file, upload that instead?";
            if (File.Exists(localSprxName) && this.Platform.Ask(question) == QuestionResult.Yes)
            {
                this.Pipeline.Accessor.UploadFile(localSprxName, sprxPath);
            }
            else if (File.Exists(Path.Combine(updatedSprxPath, localSprxName)))
            {
                using Stream writeStream = this.Pipeline.Accessor.OpenWrite(sprxPath);
                using FileStream readStream = File.OpenRead(Path.Combine(updatedSprxPath, localSprxName));

                readStream.CopyTo(writeStream);
                writeStream.Flush();
            }
            else
            {
                using Stream writeStream = this.Pipeline.Accessor.OpenWrite(sprxPath);
                using Stream? readStream = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream($"{resourceSprxPath}.{localSprxName}");

                if (readStream == null)
                {
                    this.Fail($"The sprx file for {this.Pipeline.Accessor.GetType().Name} is missing from this build! " +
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