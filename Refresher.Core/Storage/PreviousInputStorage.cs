using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Storage;

/// <summary>
/// Stores used inputs in pipelines for use in later sessions of Refresher.
/// </summary>
public static class PreviousInputStorage
{
    private const string ApplicationDirectory = "Refresher";
    private const string FileName = "inputs.ini";
    private static readonly string DirectoryPath;
    private static readonly string FilePath;
    
    private static UserEnteredInputs? Inputs;
    
    static PreviousInputStorage()
    {
        string appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        DirectoryPath = Path.Combine(appData, ApplicationDirectory);
        FilePath = Path.Combine(appData, ApplicationDirectory, FileName);
    }

    public static UserEnteredInputs Read()
    {
        // Return in-memory cache if already loaded
        if (Inputs != null)
            return Inputs;

        // Read from file if it exists, otherwise create new object and expect it to be written later.
        if (File.Exists(FilePath))
        {
            using FileStream stream = File.OpenRead(FilePath);
            using StreamReader reader = new(stream);
            Inputs = UserEnteredInputs.FromIni(reader);
        }
        else
        {
            Inputs = new();
        }
        
        return Inputs;
    }

    public static void Write(UserEnteredInputs inputs)
    {
        Inputs = inputs;

        Directory.CreateDirectory(DirectoryPath);
        File.WriteAllText(FilePath, inputs.ToIni());
    }
}