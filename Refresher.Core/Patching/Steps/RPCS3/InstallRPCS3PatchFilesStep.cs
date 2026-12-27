using Refresher.Core.Patching.Pipelines;
using PatchGenerator;
using System.Reflection;
using Refresher.Core.Accessors;

namespace Refresher.Core.Patching.Steps.RPCS3;

public class InstallRPCS3PatchFilesStep : Step 
{
    public InstallRPCS3PatchFilesStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Generating Patchwork RPCS3 patch configuration";
    public override float Progress { get; protected set; }

    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        List<PatchworkServer> servers = [];
        List<PatchworkGameConfig> games = [];
        PatchworkJoinKeyConfig joinKey;

        if (string.IsNullOrEmpty(this.UserInputs.EnteredServerUrl))
            return this.Fail("You didn't specify the server URL to patch to! \n\nPatch was cancelled.");

        PatchworkServer server = new();

        if (this.Pipeline.AutoDiscover != null)
        {
            server.Name = this.Pipeline.AutoDiscover.ServerBrand;
            server.Description = this.Pipeline.AutoDiscover.ServerDescription;
            server.CustomDigest = this.Pipeline.AutoDiscover.UsesCustomDigestKey ?? false
                ? "CustomServerDigest" : null;
        } 
        else
        {
            server.Name = $"{this.UserInputs.EnteredServerUrl}"; // shrug
            server.Description = "No description provided";
            server.CustomDigest = null;
        }

        server.Owner = "HugeSpaceship Team - https://git.valtek.uk/HugeSpaceship";
        server.PrimaryUrl = this.UserInputs.EnteredServerUrl;

        joinKey.EnableJoinKey = this.UserInputs.EnableJoinKey;
        joinKey.JoinKey = this.UserInputs.EnteredJoinKey;

        // In the future maybe we can find a way to add more servers, but since
        // the generator expects this it will just have to be awkward for now
        servers.Add(server);

        this.Progress = 0.33f;

        PatchFile? patchFile = GeneratePatches(games, servers, joinKey);
        if (patchFile == null)
            return this.Fail($"A resource for the \"{this.Pipeline.Name}\" pipeline is missing from this build! " +
                $"Please tell a developer on Discord/GitHub! \n\nPatch was cancelled.");
        this.InstallPatch(patchFile.Value);

        this.Progress = 0.66f;

        PatchConfig patchConfig = this.GeneratePatchConfig(patchFile.Value);
        this.InstallPatchConfig(patchConfig);

        this.Progress = 1.0f;

        return Task.CompletedTask;
    }

    private static PatchFile? GeneratePatches
    (
        List<PatchworkGameConfig> games, 
        List<PatchworkServer> servers, 
        PatchworkJoinKeyConfig? joinKey
    )
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        string rpcs3ResourcePath = "Refresher.Core.Resources.rpcs3";

        // This sucks
        IEnumerable<string> lbpdefsResources = assembly.GetManifestResourceNames()
            .Where(n => n.StartsWith($"{rpcs3ResourcePath}.lbpdefs", StringComparison.Ordinal));

        foreach (string resource in lbpdefsResources)
        {
            StreamReader gameConfigStream = new(
                assembly.GetManifestResourceStream(resource)!);
            if (gameConfigStream == null)
                return null;

            games.Add(PatchworkGameConfig.From(gameConfigStream.ReadToEnd()));
        }

        using Stream prxStream = assembly.GetManifestResourceStream($"{rpcs3ResourcePath}.patchwork.prx")!;
        if (prxStream == null)
            return null;

        return PatchFile.From(prxStream, games, servers, joinKey);
    }

    private void InstallPatch(PatchFile patchFile)
    {
        PatchAccessor.Try(this, () => {
            string patchPath = "../patches/patchwork_patch.yml"; // :nails:

            if (this.Pipeline.Accessor!.FileExists(patchPath))
                this.Pipeline.Accessor!.RemoveFile(patchPath);

            using Stream outputFile = this.Pipeline.Accessor!.OpenWrite(patchPath);
            patchFile.WriteTo(outputFile);
        });
    }

    private PatchConfig GeneratePatchConfig(PatchFile patchFile)
    {
        PatchConfig patchConfig = new PatchConfig();

        PatchAccessor.Try(this, () =>
        {
            string patchConfigPath = "../patch_config.yml"; // :nails:

            if (this.Pipeline.Accessor!.FileExists(patchConfigPath))
            {
                using Stream inputConfigFile = this.Pipeline.Accessor!.OpenRead(patchConfigPath);
                using StreamReader inputConfigFileReader = new(inputConfigFile);

                patchConfig = PatchConfig.From(inputConfigFileReader.ReadToEnd());
            }
        });

        patchConfig.AddAllPatchesFromPatchFile(patchFile, new PatchSettings { Enabled = true });

        return patchConfig;
    }

    private void InstallPatchConfig(PatchConfig patchConfig)
    {
        PatchAccessor.Try(this, () =>
        {
            string patchConfigPath = "../patch_config.yml"; // :nails:

            if (this.Pipeline.Accessor!.FileExists(patchConfigPath))
                this.Pipeline.Accessor!.RemoveFile(patchConfigPath);

            using Stream outputConfigFile = this.Pipeline.Accessor!.OpenWrite(patchConfigPath);
            patchConfig.WriteTo(outputConfigFile);
        });
    }
}
