using System.Text;
using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class UploadBluesphereTokenStep : Step
{
    public UploadBluesphereTokenStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Uploading your Bluepshere auth token";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(this.UserInputs.BluesphereToken))
        {
            return this.Fail("You didn't specify your Bluesphere token!");
        }

        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor!;

        if (this.Pipeline.Accessor!.FileExists(PS4PatchAccessor.RemoteBluesphereTokenPath))
            this.Pipeline.Accessor.RemoveFile(PS4PatchAccessor.RemoteBluesphereTokenPath);   

        using Stream writeStream = this.Pipeline.Accessor.OpenWrite(PS4PatchAccessor.RemoteBluesphereTokenPath);
        using Stream readStream = new MemoryStream(Encoding.UTF8.GetBytes(this.UserInputs.BluesphereToken));

        readStream.CopyTo(writeStream);
        writeStream.Flush();
        
        return Task.CompletedTask;
    }
}