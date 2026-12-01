namespace Refresher.Core.Accessors;

public class PS4PatchAccessor : FTPPatchAccessor, IDisposable
{
    public string? CachedBluesphereConfigPath;
    public string? CachedGoldhenPatchConfigPath;

    // Port defaults to what Goldhen defaults to, but it allows the user to set a different port,
    // so we're allowing it to also be set here.
    public PS4PatchAccessor(string remoteIp, int remotePort = 2121) : base(remoteIp, remotePort)
    {
        // Nothing special for now
    }
}