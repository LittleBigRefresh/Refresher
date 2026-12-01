using Eto.Drawing;
using Eto.Forms;
using Refresher.Core.Patching.Controllers.Lbp;
using Refresher.Core.Patching.Pipelines;
using Refresher.UI.Items;

namespace Refresher.UI.PatchForms;

public class Lbp3PS4PatchForm : PipelineForm
{
    protected override Type ControllerType => typeof(Lbp3PS4BluesphereController);
    protected Ps4ConnectionInput Ps4ConnectionInput { get; set; }
    protected override Button ConnectButton => this.Ps4ConnectionInput.PortLabelRow.SideButton!;
    protected LabelledRow BluesphereTokenRow { get; set; }
    protected TextBox BluesphereTokenInput { get; set; }

    public Lbp3PS4PatchForm() : this(null)
    {
        
    }
    
    public Lbp3PS4PatchForm(AutoApplyInformation? autoApply) : base(autoApply)
    {
        // Init and add the GUI components
        this.Content = new StackLayout([
            new((this.Ps4ConnectionInput = new Ps4ConnectionInput(this.OnConnect)).Row),
            new((this.BluesphereTokenRow = new LabelledRow(this.BluesphereTokenInput = new TextBox
            {
                Text = "",
                PlaceholderText = "(Paste your own auth token here)"
            }, "Your Bluesphere login token", "Paste your own authentication token from Bluesphere's website")).Row),
            new((this.ServerUrlInput = new ServerUrlInput(this.OnAutoDiscoverClick)).Row),
            new((this.JoinKeyInput = new JoinKeyInput(this.OnCopyJoinKeyClick)).Row),

            (this.LogDisplay = new PatchLogDisplay()).StackItem,
            new((this.ProgressBars = new PatchProgressBars()).Row),

            this.PatchButton = new Button(this.OnPatchButtonClick) { Text = "Apply Patch!" },
            //this.RevertPatchButton = new Button(this.OnRevertPatchClick) { Text = "Revert Patch" }, // TODO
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
    }

    protected override void AddFormInputsToController()
    {
        base.AddFormInputsToController();

        UserEnteredInputs inputs = this.Controller.Context.UserInputs;
        inputs.PS4ConsoleIP = this.Ps4ConnectionInput.IpInput.Text;

        if (!int.TryParse(this.Ps4ConnectionInput.PortInput.Text, out int ps4Port))
        {
            this.Platform.ErrorPrompt("The PS4 FTP port you entered is not a number!");
            return;
        }
        inputs.PS4ConsolePort = ps4Port;
    }
}