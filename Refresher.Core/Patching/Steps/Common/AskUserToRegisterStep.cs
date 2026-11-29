using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;

namespace Refresher.Core.Patching.Steps.Common;

public class AskUserToRegisterStep : Step
{
    public AskUserToRegisterStep(Pipeline pipeline) : base(pipeline)
    {}

    public override string Name { get; } = "Asking if you want to register";
    public override float Progress { get; protected set; }
    public override Task ExecuteAsync(CancellationToken cancellationToken = default)
    {
        // TODO have AutoDiscover allow the server to include a dedicated registration page URL because doing it like this sucks.
        // TODO don't show the prompt if that URL is null
        // TODO allow user to set this prompt to not show at all
        QuestionResult result = this.Platform.Ask(
            "Patch successful!\r\n\r\n" +
                "Some servers like Bonsai require registering an account to play. " +
                "Would you like to open the server's website?");

        if (result == QuestionResult.Yes)
        {
            try
            {
                Uri oldUri = new(this.Pipeline.Context.GetServerUrl());
                UriBuilder builder = new()
                {
                    Host = oldUri.Host,
                    Scheme = "https",
                    Path = "/register",
                    Port = 443,
                };

                this.Platform.OpenUrl(builder.Uri);
            }
            catch (Exception e)
            {
                RefresherState.Logger.LogWarning(LogType.Platform, "Failed to open server URL: " + e.Message);
                this.Platform.WarnPrompt("Sorry, we couldn't open the URL. You can usually reach it by using the same link as the one you gave to Refresher.");
            }
        }

        return Task.CompletedTask;
    }
}