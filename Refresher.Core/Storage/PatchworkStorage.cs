namespace Refresher.Core.Storage;

/// <summary>
/// Stores Patchwork version and PRX module updates
/// </summary>
public static class PatchworkStorage
{
    private const string ApplicationDirectory = "Refresher";
    private const string PatchworkDirectory = "patchwork";
    public static readonly string FullPatchworkDirectory;
    public static readonly string PatchworkVersionFilePath;
    public static readonly string PatchworkPS3Path;
    public static readonly string PatchworkRPCS3Path;
    
    static PatchworkStorage()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        FullPatchworkDirectory = Path.Combine(appData, ApplicationDirectory, PatchworkDirectory);
        PatchworkVersionFilePath = Path.Combine(FullPatchworkDirectory, "version.txt");
        PatchworkPS3Path = Path.Combine(FullPatchworkDirectory, "ps3");
        PatchworkRPCS3Path = Path.Combine(FullPatchworkDirectory, "rpcs3");
    }

    public static string ReadPatchworkVersion()
    {
        if (File.Exists(PatchworkVersionFilePath))
        {
            using FileStream stream = File.OpenRead(PatchworkVersionFilePath);
            using StreamReader reader = new(stream);
            string version = reader.ReadToEnd(); // TODO: Validate version before returning
            return version;
        }

        return "0.0"; // Just force an update
    }

    public static void WritePatchworkVersion(string version)
    {
        using FileStream stream = File.Create(PatchworkVersionFilePath);
        using StreamWriter writer = new(stream);
        writer.Write(version);
    }
}