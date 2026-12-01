using Refresher.Core.Accessors;
using Refresher.Core.Helpers;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class AddInputsToBluesphereConfigStep : Step
{
    public AddInputsToBluesphereConfigStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Adding your inputs to the bluesphere.ini config";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor!;
        string file = File.ReadAllText(accessor.CachedBluesphereConfigPath!); // TODO should we handle this?
        RefresherState.Logger.LogDebug(LogType.PS4, $"Received bluesphere.ini: {file}");

        string configGroup =
        $"""
        [LittleBigPlanet3]
        customServerEnabled = true
        serverUrl = {this.Pipeline.Context.GetServerUrl()}
        digestKey = {((this.AutoDiscover?.UsesCustomDigestKey ?? false) ? "CustomServerDigest" : "")}
        headlessMode = false
        lobbyPassword = {this.UserInputs.EnteredJoinKey}
        randomizeNetworkKey = {string.IsNullOrEmpty(this.UserInputs.EnteredJoinKey).ToString().ToLower()}
        """; // ToLower so we get true/false instead of True/False

        file = IniHelper.LazilyOverwriteGroupChunk(file, "LittleBigPlanet3", configGroup);

        RefresherState.Logger.LogDebug(LogType.PS4, $"Edited bluesphere.ini: {file}");
        File.WriteAllText(accessor.CachedBluesphereConfigPath!, file);

        return Task.CompletedTask;
    }
}