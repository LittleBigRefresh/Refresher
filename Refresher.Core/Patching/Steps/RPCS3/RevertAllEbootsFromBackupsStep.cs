using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.RPCS3;

public class RevertAllEbootsFromBackupsStep : Step
{
    public RevertAllEbootsFromBackupsStep(Pipeline pipeline) : base(pipeline)
    {}
    
    public override string Name { get; } = "Reverting all EBOOTs from backups";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        if (this.Pipeline.GameList == null)
            return this.Fail("Game list was not downloaded.");

        PatchAccessor.Try(this, () =>
        {
            foreach (GameInformation game in this.Pipeline.GameList)
            {
                string gamePath = $"game/{game.TitleId}";
                string usrDir = Path.Combine(gamePath, "USRDIR");
                string eboot = Path.Combine(usrDir, "EBOOT.BIN");
                string backup = Path.Combine(usrDir, "EBOOT.BIN.ORIG");

                if (!this.Pipeline.Accessor!.FileExists(backup))
                    continue;
                
                RefresherState.Logger.LogInfo(LogType.Accessor, $"Reverting legacy patch for '{game.Name}'...");

                if (this.Pipeline.Accessor!.FileExists(eboot))
                    this.Pipeline.Accessor.RemoveFile(eboot);

                this.Pipeline.Accessor.CopyFile(backup, eboot);
                this.Pipeline.Accessor.RemoveFile(backup); // Just so we don't redo this delete/copy every time we repatch
            }
        });

        this.Progress = 1.0f;
        return Task.CompletedTask;
    }
}