using Refresher.Core.Accessors;
using Refresher.Core.Patching.Pipelines;

namespace Refresher.Core.Patching.Steps.PS3;

public class SetupPS4AccessorStep : Step
{
    public SetupPS4AccessorStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Preparing to access files on your PS4";
    public override float Progress { get; protected set; }
    public const int DefaultFTPPort = 2121; // GoldHEN defaults to this

    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        string? remoteIp = this.UserInputs.PS4ConsoleIP;
        int? remotePort = this.UserInputs.PS4ConsolePort;
        if (string.IsNullOrWhiteSpace(remoteIp))
        {
            return this.Fail("PS4 Console IP is empty! You must enter your jailbroken PS4's IP address before using this option! \n\nOperation was cancelled.");
        }
        if (remotePort == null)
        {
            this.Platform.WarnPrompt($"PS4 FTP port is empty or not a number! \n\nWe will default to {DefaultFTPPort}, but if connection to your PS4 fails, try setting the field to the port number your GoldHEN is using!");
            remotePort = DefaultFTPPort;
        }

        RefresherState.Logger.LogDebug(LogType.PS3, $"Using PS4 IP {remoteIp} and port {remotePort}");
        
        try
        {
            this.Pipeline.Accessor = new PS4PatchAccessor(remoteIp, remotePort.Value);
        }
        catch (Exception ex)
        {
            this.Fail($"Could not connect to your PS4 via FTP ({remoteIp}:{remotePort})! \n\nMake sure that GoldHEN's FTP server is running, your PS4 is in the same local network as this computer, and that you've entered the correct IP and port!\n\nError message: {ex.Message}");
        }

        return Task.CompletedTask;
    }
}