using Refresher.Core.Patching.Pipelines;
using System.Net;
using System.Security.Cryptography;

namespace Refresher.Core.Patching.Steps.Common;

// TODO: This step is unused temporarily, needs configuration, platform switching, and data storage
public class UpdatePatchworkFilesStep : Step
{
    public UpdatePatchworkFilesStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Downloading latest Patchwork SPRX module";
    public override float Progress { get; protected set; }

    // TODO: Use PatchworkStorage to store/read all needed data recieved from server

    // TODO: Get these from the server, 
    private readonly int PatchworkMajor = 2;
    private readonly int PatchworkMinor = 0; 

    // TODO: Get from some configuration
    private readonly string UpdateServerUrl = "http://127.0.0.1:8000";
    
    // TODO: This currently only requests /ps3-update, rpcs3 side is not implemented on server
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        HttpClient httpClient = new();
        HttpRequestMessage request = new() {
            Method = HttpMethod.Get,
            RequestUri = new($"{this.UpdateServerUrl}/ps3-update"),
        };
        request.Headers.Add("X-Patchwork-Client-Version", $"{this.PatchworkMajor}.{this.PatchworkMinor}");

        HttpResponseMessage response = httpClient.Send(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            return this.Fail("Update server indicated failure");
        }

        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return Task.CompletedTask;
        }

        this.Progress = 0.5f;

        if (response.StatusCode == HttpStatusCode.OK)
        {   
            Stream responseStream = response.Content.ReadAsStream(cancellationToken);
            Stream outputFile = File.Create("patchwork.sprx");
            responseStream.CopyTo(outputFile);
            outputFile.Position = 0;

            string fileHash = Convert.ToHexString(SHA256.HashData(outputFile));
            if (!response.Headers.TryGetValues("X-Patchwork-Sprx-Hash", out IEnumerable<string>? responseHash))
                return this.Fail("Could not read response hash");

            if (!string.Equals(fileHash, responseHash.First(), StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(fileHash);
                Console.WriteLine(responseHash.First());
                return this.Fail("The hash of the downloaded file did not match");
            }
            
        }

        return Task.CompletedTask;
    }
}
