using Refresher.Core.Accessors;
using Refresher.Core.Helpers;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS4;

public class AddBluespherePrxToPluginsStep : Step
{
    public AddBluespherePrxToPluginsStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Adding Bluesphere's LBP3Plugin.prx module to Goldhen's patches.ini config";
    public override float Progress { get; protected set; }
    public static readonly string[] LBP3TitleIDs = [
        "CUSA00063",
        "CUSA00762",
        "CUSA00473",
        "CUSA00693",
        "CUSA00810",
    ];

    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        PS4PatchAccessor accessor = (PS4PatchAccessor)this.Pipeline.Accessor!;
        string file = File.ReadAllText(accessor.CachedGoldhenPluginConfigPath!); // TODO should we handle this?
        RefresherState.Logger.LogDebug(LogType.PS4, $"Received plugins.ini: {file}");

        // TODO should we leave paths for other unknown plugins in, instead of overwriting everything for LBP3?
        foreach (string titleID in LBP3TitleIDs)
        {
            file = IniHelper.LazilyOverwriteGroupChunk(file, titleID, $"[{titleID}]\n{PS4PatchAccessor.RemoteBluespherePrxPath}");
        }

        RefresherState.Logger.LogDebug(LogType.PS4, $"Edited plugins.ini: {file}");
        File.WriteAllText(accessor.CachedGoldhenPluginConfigPath!, file);
        return Task.CompletedTask;
    }
}