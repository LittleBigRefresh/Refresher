using System.Diagnostics;
using System.Text;
using Eto.Drawing;
using Eto.Forms;
using NotEnoughLogs;
using Refresher.Core;
using Refresher.Core.Logging;
using Refresher.Core.Patching;
using Refresher.Core.Patching.Controllers;
using Refresher.Core.Patching.Pipelines;
using Refresher.Core.Platform;
using Refresher.Core.Storage;
using Refresher.UI.Items;

namespace Refresher.UI;

public abstract class PipelineForm : RefresherForm, IAccessesPlatform
{
    protected abstract Type ControllerType { get; }
    protected Pipeline CurrentPipeline => this.Controller.CurrentPipeline;
    protected PipelineController Controller { get; }

    protected Ps3ConnectionInput? Ps3ConnectionInput { get; set; }
    protected Rpcs3ConnectionInput? Rpcs3ConnectionInput { get; set; }
    protected LegacyRpcs3ConnectionInput? LegacyRpcs3ConnectionInput { get; set; }
    protected Ps4ConnectionInput? Ps4ConnectionInput { get; set; }
    protected Button? ConnectButton => this.Ps3ConnectionInput?.LabelRow.SideButton
        ?? this.Rpcs3ConnectionInput?.LabelRow.SideButton
        ?? this.Ps4ConnectionInput?.PortLabelRow.SideButton;

    protected Button? PatchButton { get; set; }
    protected Button? RevertPatchButton { get; set; }
    protected Button? AutoDiscoverButton => this.ServerUrlInput?.AutoDiscoverButton;
    protected PatchProgressBars ProgressBars { get; set; } = new();
    protected PatchLogDisplay LogDisplay { get; set; } = new();
    
    protected TableLayout FormLayout { get; set; } = new();
    protected GameListDropdown? GamesDropDown { get; set; }

    // We need references to these so we can easily access their values when filling them into the pipeline,
    // or incase we need to change the value (e.g. AutoDiscover)
    protected ServerUrlInput? ServerUrlInput { get; set; }
    protected EnableJoinKeyInput? EnableJoinKeyInput { get; set; }
    protected JoinKeyInput? JoinKeyInput { get; set; }

    protected AutoApplyInformation? AutoApply { get; set; }
    public new IPlatformInterface Platform { get; set; }
    
    protected bool UsedAutoDiscover { get; set; } = false;
    protected bool AutoDiscoverCompleted { get; set; } = false;
    protected bool IsConnectedToTarget { get; set; } = false;


    public PipelineForm() : this(null)
    {
        
    }
    
    public PipelineForm(AutoApplyInformation? autoApply) : base("Patch", new Size(700, 700), false)
    {
        this.AutoApply = autoApply;
        this.Platform = new EtoPlatformInterface(this);

        this.Controller = (PipelineController)Activator.CreateInstance(this.ControllerType)!;
        this.Controller.Initialize(this.Platform);

        this.UpdateSubtitle(this.Controller.Name);

        RefresherState.Log += this.OnLog;
    }

    // This must run after the subclass has initialized its components, mostly because this would
    // otherwise try to access uninitialized components.
    protected void InitializeFormUpdating()
    {
        // Autofill saved inputs (controller will already have loaded them at this point)
        UserEnteredInputs userInputs = this.Controller.Context.UserInputs;

        if (this.ServerUrlInput != null)
            this.ServerUrlInput.Input.Text = userInputs.EnteredServerUrl;

        if (this.EnableJoinKeyInput != null)
            this.EnableJoinKeyInput.Input.Checked = userInputs.EnableJoinKey;

        if (this.JoinKeyInput != null)
            this.JoinKeyInput.Input.Text = userInputs.EnteredJoinKey;
        
        if (this.Ps3ConnectionInput != null)
            this.Ps3ConnectionInput.Input.Text = userInputs.ConsoleIP;
        
        if (this.Rpcs3ConnectionInput != null)
            this.Rpcs3ConnectionInput.DevHdd0Picker.FilePath = userInputs.Rpcs3DevHdd0Path;

        if (this.Ps4ConnectionInput != null)
        {
            this.Ps4ConnectionInput.IpInput.Text = userInputs.PS4ConsoleIP;
            this.Ps4ConnectionInput.PortInput.Text = userInputs.PS4ConsolePort + "";
        }

        if (this.LegacyRpcs3ConnectionInput != null)
            this.LegacyRpcs3ConnectionInput.DevHdd0Picker.FilePath = userInputs.Rpcs3DevHdd0Path;
        
        // Not setting dropdown to title ID here because it'll always be disabled, and its contents
        // will always be reset on connection, so do it later.

        Thread progressThread = new(() =>
        {
            while (!this.IsDisposed && Application.Instance != null && !Application.Instance.IsDisposed)
            {
                try
                {
                    Application.Instance.Invoke(this.UpdateFormState);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (NullReferenceException)
                {
                    break;
                }
                Thread.Sleep(this.CurrentPipeline.State == PipelineState.Running ? 10 : 250);
            }
        });
        
        progressThread.Start();
        
        this.UpdateFormState();

        if(this._shouldTriggerOnConnect || (this.AutoApply?.AutomaticallyApply ?? false))
            this.OnConnect(this, EventArgs.Empty);

        if (this.AutoApply?.AutomaticallyDiscover ?? false)
            this.OnAutoDiscoverClick(null, EventArgs.Empty);

        if (this.AutoApply?.AutomaticallyApply ?? false)
        {
            new Thread(() =>
            {
                while (!this.UsedAutoDiscover || !this.IsConnectedToTarget)
                {
                    Thread.Sleep(20);
                }

                Application.Instance.Invoke(() =>
                {
                    this.OnPatchButtonClick(null, EventArgs.Empty);
                });
            }).Start();
        }
    }

    /// <returns>
    /// Whether the form GUI was updated.
    /// </returns>
    protected virtual bool UpdateFormState()
    {
        if (this.Controller == null)
        {
            RefresherState.Logger.LogWarning(LogType.PatchForm, $"Controller is null, not updating form state");
            return false;
        }
        
        bool isAnyPipelineRunning = this.Controller.IsAnyPipelineRunning;

        if (this.ProgressBars != null)
        {
            // adjust progress bars
            this.ProgressBars.PipelineProgressBar.Value = (int)((this.CurrentPipeline.Progress) * 100);
            this.ProgressBars.PipelineProgressBar.ToolTip = this.CurrentPipeline.State.ToString();

            this.ProgressBars.StepProgressBar.Value = (int)(this.CurrentPipeline.CurrentProgress * 100);
            this.ProgressBars.StepProgressBar.ToolTip = this.CurrentPipeline.CurrentStep?.ToString() ?? "No step running yet";

            // highlight progress bars while a pipeline is running
            this.ProgressBars.StepProgressBar.Enabled = isAnyPipelineRunning;
            this.ProgressBars.PipelineProgressBar.Enabled = isAnyPipelineRunning;
        }

        // disable other things
        this.FormLayout.Enabled = !isAnyPipelineRunning;

        // For every pipeline's execution button: disable while any pipeline is running,
        // but not if the button belongs to the running pipeline in question, so it can be cancelled.
        if(this.AutoDiscoverButton != null && this.Controller.AutoDiscoverPipeline != null)
        {
            // TODO ability to unlock AutoDiscover again, to re-enable this button without restarting Refresher
            bool enableAutoDiscover = (!isAnyPipelineRunning || this.Controller.AutoDiscoverPipeline.IsRunning)
                && !this.UsedAutoDiscover;

            this.AutoDiscoverButton.Enabled = enableAutoDiscover;
            if (this.ServerUrlInput != null)
            {
                this.ServerUrlInput.Input.Enabled = enableAutoDiscover;
            }

            this.AutoDiscoverButton.Text = this.Controller.AutoDiscoverPipeline.GetStateText();
        }

        if(this.ConnectButton != null && this.Controller.TargetPlatformConnectPipeline != null)
        {
            bool enableConnectionInput = (!isAnyPipelineRunning || this.Controller.TargetPlatformConnectPipeline.IsRunning)
                && !this.IsConnectedToTarget;

            // No need to enable button if the user is connected, but maybe we do want an unlock option for this too in the future?
            this.ConnectButton.Enabled = enableConnectionInput;
            this.ConnectButton.Text = this.Controller.TargetPlatformConnectPipeline.GetStateText();

            if (this.Rpcs3ConnectionInput != null)
                this.Rpcs3ConnectionInput.DevHdd0Picker.Enabled = enableConnectionInput;

            if (this.LegacyRpcs3ConnectionInput != null)
                this.LegacyRpcs3ConnectionInput.DevHdd0Picker.Enabled = enableConnectionInput;

            if (this.Ps3ConnectionInput != null)
                this.Ps3ConnectionInput.Input.Enabled = enableConnectionInput;

            if (this.Ps4ConnectionInput != null)
            {
                this.Ps4ConnectionInput.IpInput.Enabled = enableConnectionInput;
                this.Ps4ConnectionInput.PortInput.Enabled = enableConnectionInput;
            }
        }
            
        if (this.RevertPatchButton != null && this.Controller.RevertPatchPipeline != null)
        {
            this.RevertPatchButton.Enabled =
                (!isAnyPipelineRunning || this.Controller.RevertPatchPipeline.IsRunning) &&
                this.IsConnectedToTarget == true;
        }
        
        if(this.PatchButton != null)
        {
            // If ConnectButton is null, we probably aren't requiring a platform connection (non-legacy rpcs3)
            this.PatchButton.Enabled =
                (!isAnyPipelineRunning || this.Controller.MainPipeline.IsRunning) &&
                (this.IsConnectedToTarget == true || this.ConnectButton == null);

            this.PatchButton.Text = this.Controller.MainPipeline.GetStateText();
        }

        if (this.JoinKeyInput != null && 
            this.EnableJoinKeyInput != null &&
            this.JoinKeyInput.LabelRow.SideButton != null)
        {
            bool enabled = EnableJoinKeyInput.Input.Checked == true;
            this.JoinKeyInput.LabelRow.Label.Visible = enabled;
            this.JoinKeyInput.LabelRow.SideButton.Visible = enabled;
            this.JoinKeyInput.Input.Visible = enabled;
        }

        return true;
    }

    protected bool _shouldTriggerOnConnect = false;

    private void AddFormInputsToControllerInternal()
    {
        this.Controller.ResetAll();

        // Already fill in data for all components available here, and then let sub-class fill in additional data
        // from its own components.
        // Defaulting to what's already set in the context for inputs not used in this form will help us
        // keep saved inputs from other forms when we re-serialize the inputs.ini, so we don't lose them
        // just because the user has used another form. The steps of the current controller shouldn't care anyway.
        UserEnteredInputs inputs = this.Controller.Context.UserInputs;

        inputs.EnteredServerUrl = this.ServerUrlInput?.Input.Text ?? inputs.EnteredServerUrl;
        inputs.EnableJoinKey = this.EnableJoinKeyInput?.Input.Checked == true;
        inputs.EnteredJoinKey = this.JoinKeyInput?.Input.Text ?? inputs.EnteredJoinKey;
        inputs.TitleID = this.GamesDropDown?.Dropdown.SelectedKey ?? inputs.TitleID;
        if (this.Rpcs3ConnectionInput != null)
            inputs.Rpcs3DevHdd0Path = this.Rpcs3ConnectionInput?.DevHdd0Picker.FilePath ?? inputs.Rpcs3DevHdd0Path;
        if (this.LegacyRpcs3ConnectionInput != null)
            inputs.Rpcs3DevHdd0Path = this.LegacyRpcs3ConnectionInput?.DevHdd0Picker.FilePath ?? inputs.Rpcs3DevHdd0Path;
        inputs.ConsoleIP = this.Ps3ConnectionInput?.Input.Text ?? inputs.ConsoleIP;

        if (this.Ps4ConnectionInput != null)
        {
            inputs.PS4ConsoleIP = this.Ps4ConnectionInput.IpInput.Text;
            inputs.PS4ConsolePort = int.TryParse(this.Ps4ConnectionInput.PortInput.Text, out int ps4Port) ? ps4Port : null; // accessor step will properly validate this
        }
        
        RefresherState.Logger.LogDebug(LogType.Pipeline, $"AddFormInputsToControllerInternal server URL input: {this.ServerUrlInput?.Input.Text}, context {this.Controller.Context.UserInputs.EnteredServerUrl}, AD {this.Controller.Context.AutoDiscover?.Url}");

        this.AddFormInputsToController();
    }

    protected virtual void AddFormInputsToController()
    {
        // For additional inputs not already handled above
    }
    
    protected virtual void OnConnect(object? sender, EventArgs e)
    {
        Pipeline? connectPipeline = this.Controller.TargetPlatformConnectPipeline;

        if (connectPipeline == null)
        {
            this.Platform.ErrorPrompt($"Cannot connect to your target platform, because the responsible pipeline is missing! Please report this as an issue!");
            return;
        }

        if (connectPipeline.IsRunning)
        {
            connectPipeline.Cancel();
            return;
        }
        
        if (this.Controller.IsAnyPipelineRunning)
        {
            this.Platform.ErrorPrompt($"Cannot connect to a platform while there are any pipelines running! Wait for them to finish, or cancel them and then try again!");
            return;
        }
        
        this.AddFormInputsToControllerInternal();
        
        Task.Run(async () =>
        {
            try
            {
                bool success = await this.Controller.ExecutePipeline(connectPipeline);
                if (!success) return;

                await Application.Instance.InvokeAsync(() =>
                {
                    this.IsConnectedToTarget = true;
                    this.UpdateFormState();
                });

                if (this.GamesDropDown != null)
                {
                    List<GameInformation>? games = connectPipeline.Context.GameList;
                    if (games != null)
                    {
                        await Application.Instance.InvokeAsync(() =>
                        {
                            this.HandleGameList(games);
                        });
                    }
                    else
                    {
                        // If we have a game dropdown, but the connection pipeline hasn't set the game list to anything, tell the user,
                        // because we should not have a game dropdown if this pipeline won't set it.
                        this.Platform.ErrorPrompt("We have successfully connected to your platform, but we couldn't load your game data, so you won't be able to select a game! Please report this as an issue!");
                        return;
                    }
                }
            }
            // TODO these exceptions should be caught and shown as warning by whatever step is responsible for this
            // TODO don't show this (or show a different message) if path got auto-filled when entering the page, since this is annoying in that case.
            catch (DirectoryNotFoundException)
            {
                RefresherState.Logger.LogError(LogType.Accessor, "The games folder doesn't exist at that path. Please ensure you entered the right path.");
            }
            catch (Exception ex)
            {
                RefresherState.Logger.LogError(LogType.Pipeline, $"Unhandled error while downloading games list: {ex.Message}"); // just the message is enough for now
                SentrySdk.CaptureException(ex);
            }
        });
    }

    protected virtual void HandleGameList(List<GameInformation> games)
    {
        Debug.Assert(this.GamesDropDown != null);

        this.GamesDropDown.Dropdown.Items.Clear();

        // Automatically set dropdown to game specified by the saved title ID after dropdown is initialized,
        // but only if the title ID is actually in the game list, else the dropdown will silently take down our app or something.
        string? savedTitleId = this.Controller.Context.UserInputs.TitleID;
        bool listContainsSavedTitleId = false;
        
        foreach (GameInformation game in games)
        {
            GameItem item = new()
            {
                Text = $"{game.Name} [{game.TitleId} {game.Version}]",
                Version = game.Version ?? "00.00",
                TitleId = game.TitleId,
                Key = game.TitleId,
            };

            if (GameCacheStorage.IconExistsInCache(game.TitleId))
            {
                using Stream iconStream = GameCacheStorage.GetIconFromCache(game.TitleId);
                try
                {
                    item.Image = new Bitmap(iconStream).WithSize(new Size(64, 64));
                }
                catch (NotSupportedException)
                {
                    // Failed to set image for NPEB01899: System.NotSupportedException: No imaging component suitable to complete this operation was found.
                    // ignore for now
                }
                catch (FormatException)
                {
                    // Failed to set image for BLUS31426: System.IO.FileFormatException: The image format is unrecognized.
                    // also ignore for now

                    // FileFormatException seems to not exist, but this page mentions it extending FormatException:
                    // https://learn.microsoft.com/en-us/dotnet/api/system.io.fileformatexception
                }
                catch(Exception e)
                {
                    // TODO should this be just a debug message? Doesn't seem important
                    RefresherState.Logger.LogWarning(LogType.InfoRetrieval, $"Failed to set image for {game}: {e.Message}");
                }
            }

            this.GamesDropDown.Dropdown.Items.Add(item);

            if (!string.IsNullOrWhiteSpace(savedTitleId) && savedTitleId == item.TitleId)
            {
                listContainsSavedTitleId = true;
            }
        }

        this.GamesDropDown.Dropdown.Enabled = true;
        RefresherState.Logger.LogDebug(LogType.InfoRetrieval, $"Game dropdown initialized with {this.GamesDropDown.Dropdown.Items.Count} items!");
        RefresherState.Logger.LogDebug(LogType.InfoRetrieval, $"Saved title ID '{savedTitleId}' is in dropdown: {listContainsSavedTitleId}.");
        
        // Auto-set to saved input now, now that our dropdown is fully initialized.
        // Unlike the other inputs, this one will throw if we try to set it to null, apparently.
        // Unset title ID if it doesn't actually exist in our list, so it won't secretly be used by the pipelines without the user knowing;
        // in this case it likely won't matter if we kick it from our saved inputs later because of this.
        if (listContainsSavedTitleId)
        {
            this.GamesDropDown.Dropdown.SelectedKey = savedTitleId;
        }
        else
        {
            this.Controller.Context.UserInputs.TitleID = null;
        }
    }

    protected virtual void OnPatchButtonClick(object? sender, EventArgs e)
    {
        Pipeline mainPipeline = this.Controller.MainPipeline;

        if (mainPipeline.IsRunning)
        {
            mainPipeline.Cancel();
            return;
        }

        // Currently, all our patch pipelines need a server URL, so this is fine for now. Once we introduce any which don't need a URL,
        // we should move these 2 checks into a Step instead.
        if (this.ServerUrlInput == null)
        {
            this.Platform.ErrorPrompt($"Cannot patch or reconfigure, because the server URL input field is missing! Please report this as an issue!");
            return;
        }

        if (string.IsNullOrWhiteSpace(this.ServerUrlInput.Input.Text))
        {
            this.Platform.ErrorPrompt( $"Cannot patch or reconfigure, because you didn't enter a server URL!");
            return;
        }
        
        if (this.Controller.IsAnyPipelineRunning)
        {
            // TODO maybe we should just show the name of the respective pipeline here? Would make more sense, especially since we differentiate them from controller names already.
            this.Platform.ErrorPrompt($"Cannot patch or reconfigure while there are any pipelines running! Wait for them to finish, or cancel them and then try again!");
            return;
        }

        RefresherState.Logger.LogDebug(LogType.Pipeline, $"OnPatchButtonClick server URL input: {this.ServerUrlInput.Input.Text}, context {this.Controller.Context.UserInputs.EnteredServerUrl}, AD {this.Controller.Context.AutoDiscover?.Url}");
        
        if (mainPipeline.State is PipelineState.Cancelled or PipelineState.Error or PipelineState.Finished)
        {
            RefresherState.Logger.LogDebug(LogType.PatchForm, $"Resetting patch pipeline before execution because state is {mainPipeline.State}");
            mainPipeline.Reset();
        }

        if (this.EnableJoinKeyInput?.Input.Checked == true)
        {
            DialogResult result = MessageBox.Show("You have enabled the use of a join key, you will not be able to use the Dive-In feature on supported servers, would you like to continue?",
            "Warning: Join Key Enabled", MessageBoxButtons.YesNo, MessageBoxType.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }
        }
        
        if (!this.UsedAutoDiscover && this.AutoDiscoverButton != null)
        {
            DialogResult result = MessageBox.Show("You haven't used AutoDiscover. Would you like to try to run it now?", "AutoDiscover",
                MessageBoxButtons.YesNoCancel, MessageBoxType.Question);
            
            // ReSharper disable once SwitchStatementHandlesSomeKnownEnumValuesWithDefault
            switch (result)
            {
                case DialogResult.Yes:
                    this.OnAutoDiscoverClick(this, EventArgs.Empty);
                    break;
                case DialogResult.No:
                    // TODO allow user to set this dialog to not show again
                    MessageBox.Show("Okay, AutoDiscover won't be used. If you have issues with this patch, try using it next time.\n" +
                                    "You can also try clicking 'Revert EBOOT' before patching to undo any server-specific patches that may cause issues.\n\n" +
                                    "Click OK to proceed with patching.", "AutoDiscover", MessageBoxType.Warning);
                    this.AutoDiscoverCompleted = true; // Just set it here so i dont have to rescope result
                    break;
                case DialogResult.Cancel:
                    return;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        this.AddFormInputsToControllerInternal();

        Task.Run(async () =>
        {
            // This hopefully shouldn't hang, but this is the simplest way to wait 
            // until autodiscover finishes without ensuring it succeeds
            while (!this.AutoDiscoverCompleted)
                Thread.Sleep(20);

            try
            {
                await this.Controller.ExecutePipeline(mainPipeline);
                await Application.Instance.InvokeAsync(() =>
                {
                    this.UpdateFormState();
                });
            }
            catch (Exception ex)
            {
                RefresherState.Logger.LogError(LogType.Pipeline, $"Unhandled error happened while patching: {ex.Message}"); // just the message is enough for now
            }
        });
    }
    
    protected virtual void OnRevertPatchClick(object? sender, EventArgs e)
    {
        Pipeline? revertPipeline = this.Controller.RevertPatchPipeline;

        if (revertPipeline == null)
        {
            this.Platform.ErrorPrompt($"Cannot revert your patch, because the responsible pipeline is missing! Please report this as an issue!");
            return;
        }

        if (revertPipeline.IsRunning)
        {
            revertPipeline.Cancel();
            return;
        }
        
        if (this.Controller.IsAnyPipelineRunning)
        {
            this.Platform.ErrorPrompt($"Cannot revert your patch while there are any pipelines running! Wait for them to finish, or cancel them and then try again!");
            return;
        }
        
        this.AddFormInputsToControllerInternal();
        
        Task.Run(async () =>
        {
            try
            {
                await this.Controller.ExecutePipeline(revertPipeline);
                await Application.Instance.InvokeAsync(() =>
                {
                    this.UpdateFormState();
                });
            }
            catch (Exception ex)
            {
                RefresherState.Logger.LogError(LogType.Pipeline, $"Unhandled error happened while reverting your game patch: {ex.Message}"); // just the message is enough for now
            }
        });
    }

    protected void OnAutoDiscoverClick(object? sender, EventArgs e)
    {
        Pipeline? autoDiscoverPipeline = this.Controller.AutoDiscoverPipeline;

        if (autoDiscoverPipeline == null)
        {
            this.Platform.ErrorPrompt($"Cannot execute AutoDiscover, because the responsible pipeline is missing! Please report this as an issue!");
            return;
        }

        if (autoDiscoverPipeline.IsRunning)
        {
            autoDiscoverPipeline.Cancel();
            return;
        }

        if (this.ServerUrlInput == null)
        {
            this.Platform.ErrorPrompt($"Cannot execute AutoDiscover, because the server URL input field is missing! Please report this as an issue!");
            return;
        }
        
        if (this.Controller.IsAnyPipelineRunning)
        {
            this.Platform.ErrorPrompt($"Cannot execute AutoDiscover while there are any pipelines running! Wait for them to finish, or cancel them and then try again!");
            return;
        }
        
        this.AddFormInputsToControllerInternal();
        
        Task.Run(async () =>
        {
            try
            {
                bool success = await this.Controller.ExecutePipeline(autoDiscoverPipeline);

                if (success)
                {
                    await Application.Instance.InvokeAsync(() =>
                    {
                        this.UsedAutoDiscover = success;
                        this.ServerUrlInput.Input.Text = autoDiscoverPipeline.Context.GetServerUrl();
                        this.UpdateFormState();
                    });
                }
                
            }
            catch (Exception ex)
            {
                RefresherState.Logger.LogError(LogType.Pipeline, $"Unhandled error happened while executing AutoDiscover: {ex.Message}"); // just the message is enough for now
            }

            this.AutoDiscoverCompleted = true;
        });
    }
    
    protected void OnCopyJoinKeyClick(object? sender, EventArgs e)
    {
        if (this.JoinKeyInput == null)
        {
            this.Platform.ErrorPrompt($"Cannot copy Join Key URL because the Join Key input is missing!");
            return;
        }
        if (string.IsNullOrWhiteSpace(this.Controller.ShorthandUrlId))
        {
            this.Platform.ErrorPrompt($"Cannot copy Join Key URL because this patch form does not seem to support it! Please report this as an issue!");
            return;
        }
        
        TextControl control = this.JoinKeyInput.Input;
        string key = control.Text;
        
        if((Keyboard.Modifiers & Keys.Shift) != 0 || (Keyboard.Modifiers & Keys.Control) != 0) 
            Clipboard.Instance.Text = $"refresher://join/{this.Controller.ShorthandUrlId}?{key}";
        else
            Clipboard.Instance.Text = $"https://go.lbpbonsai.com/join/{this.Controller.ShorthandUrlId}?{key}";

        MessageBox.Show("Copied!", "Success");
    }
    
    protected void OnViewGuideClick(object? sender, EventArgs _)
    {
        // guide link is now directly composed from the shorthand URL
        if (string.IsNullOrWhiteSpace(this.Controller.ShorthandUrlId))
        {
            MessageBox.Show("No guide exists for this patch method yet, so stay tuned!", MessageBoxType.Warning);
            return;
        }

        string url = this.Controller.GuideLink;
        this.Platform.OpenUrl(new Uri(url));
    }

    protected void OnCopyLogClick(object? sender, EventArgs e)
    {
        StringBuilder log = new();
        foreach (IListItem item in this.LogDisplay.Display.Items)
        {
            log.AppendLine(item.Text);
        }
        
        Clipboard.Instance.Text = log.ToString();
        MessageBox.Show("The log was successfully copied to the clipboard.", "Success");
    }
    
    protected void OnLog(RefresherLog log)
    {
        Application.Instance.Invoke(() =>
        {
            // somehow getting hit on sentry?
            // id REFRESHER-88
            // ReSharper disable once ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
            if (this.LogDisplay == null)
                return;
            
            this.LogDisplay.Display.Items.Add($"[{log.Level}] [{log.Category}] {log.Content}");
        
            // automatically scroll to the bottom by highlighting the last item temporarily
            this.LogDisplay.Display.SelectedIndex = this.LogDisplay.Display.Items.Count - 1;
            this.LogDisplay.Display.SelectedIndex = -1;
            
            if (log.Level <= LogLevel.Error && log.Category != nameof(LogType.Platform))
            {
                MessageBox.Show(log.Content, $"{log.Category} {log.Level.ToString()}", MessageBoxType.Error);
            }
        });
    }
}