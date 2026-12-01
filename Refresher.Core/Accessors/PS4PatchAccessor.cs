namespace Refresher.Core.Accessors;

public class PS4PatchAccessor : FTPPatchAccessor, IDisposable
{
    public const string RemoteBluesphereConfigPath = "/data/bluesphere/bluesphere.ini";
    public const string RemoteBluesphereTokenPath = "/data/bluesphere/bluesphere.txt";
    public const string RemoteBluespherePluginPath = "/data/GoldHEN/plugins/LBP3Plugin.prx";
    public const string RemoteGoldhenPluginConfigPath = "/data/GoldHEN/plugins.ini";

    public string? CachedBluesphereConfigPath;
    public string? CachedGoldhenPluginConfigPath;

    // Port defaults to what Goldhen defaults to, but it allows the user to set a different port,
    // so we're allowing it to also be set here.
    public PS4PatchAccessor(string remoteIp, int remotePort = 2121) : base(remoteIp, remotePort)
    {
        // Nothing special for now
    }
}