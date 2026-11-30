using Eto;
using Eto.Drawing;
using Eto.Forms;
using Refresher.Core.Patching.Controllers.Legacy;
using Refresher.Core.Patching.Pipelines;
using Refresher.UI.Items;

namespace Refresher.UI.PatchForms;

public class LegacyElfPatchForm : PipelineForm
{
    // TODO replace with PipelineController once we move the hardcoded steps from the base Pipeline class (e.g. AutoDiscover, eboot revert),
    // and once we make PipelineController (and superclasses of it) manage all the pipelines we need per form
    protected override Type ControllerType => typeof(ElfToElfPatchController);

    // these are not in their own classes because they're only used by this form, and nowhere else
    protected LabelledRow InputElfRow { get; set; }
    protected LabelledRow OutputElfRow { get; set; }

    protected FilePicker InputElfPicker { get; set; }
    protected FilePicker OutputElfPicker { get; set; }

    public LegacyElfPatchForm() : this(null)
    {
        
    }
    
    public LegacyElfPatchForm(AutoApplyInformation? autoApply) : base(autoApply)
    {
        // Init and add the GUI components
        this.Content = new StackLayout([
            new((this.InputElfRow = new LabelledRow(this.InputElfPicker = new FilePicker()
                {
                    FilePath = "",
                    FileAction = FileAction.OpenFile,
                }, "Input .ELF", "Select the ELF file you want to patch")).Row),

            new((this.ServerUrlInput = new ServerUrlInput(this.OnAutoDiscoverClick)).Row),

            new((this.OutputElfRow = new LabelledRow(this.OutputElfPicker = new FilePicker()
                {
                    FilePath = "",
                    FileAction = FileAction.SaveFile,
                }, "Output .ELF", "Select the path where you want to save the patched ELF file")).Row),

            (this.LogDisplay = new PatchLogDisplay()).StackItem,
            new((this.ProgressBars = new PatchProgressBars()).Row),

            this.PatchButton = new Button(this.OnPatchButtonClick) { Text = "Apply Patch!" },
            new Button(this.OnViewGuideClick) { Text = "View Guide" },
            new Button(this.OnCopyLogClick) { Text = "Copy Log (for support)" },
        ])
        {
            Padding = new Padding(0, 10, 0, 10),
            Spacing = 5,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            Size = new Size(-1, -1),
        };

        this.InitializeFormUpdating();

        UserEnteredInputs userInputs = this.Controller.Context.UserInputs;
        this.InputElfPicker.FilePath = userInputs.InputElfPath;
        this.OutputElfPicker.FilePath = userInputs.OutputElfPath;
    }

    protected override void AddFormInputsToController()
    {
        UserEnteredInputs inputs = this.Controller.Context.UserInputs;
        inputs.InputElfPath = this.InputElfPicker.FilePath;
        inputs.OutputElfPath = this.OutputElfPicker.FilePath;
    }

    protected override void OnPatchButtonClick(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(this.InputElfPicker.FilePath))
        {
            this.Platform.ErrorPrompt("Cannot patch ELF file because you haven't specified it!");
            return;
        }
        if (string.IsNullOrWhiteSpace(this.OutputElfPicker.FilePath))
        {
            this.Platform.ErrorPrompt("Cannot patch ELF file because you haven't specified where we should save the patched file!");
            return;
        }
        base.OnPatchButtonClick(sender, e);
    }
}