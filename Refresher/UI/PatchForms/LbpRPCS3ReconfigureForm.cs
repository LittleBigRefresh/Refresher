using Eto.Drawing;
using Eto.Forms;
using Refresher.Core.Patching.Controllers.Lbp;
using Refresher.UI.Items;

namespace Refresher.UI.PatchForms;

public class LbpRPCS3ReconfigureForm : PipelineForm
{
    // TODO replace with PipelineController once we move the hardcoded steps from the base Pipeline class (e.g. AutoDiscover, eboot revert),
    // and once we make PipelineController (and superclasses of it) manage all the pipelines we need per form
    protected override Type ControllerType => typeof(LbpRpcs3ReconfigureController);

    public LbpRPCS3ReconfigureForm() : this(null)
    {
        
    }
    
    public LbpRPCS3ReconfigureForm(AutoApplyInformation? autoApply) : base(autoApply)
    {
        // Init and add the GUI components
        this.Content = new StackLayout([
            new((this.Rpcs3ConnectionInput = new Rpcs3ConnectionInput(this.OnConnect)).Row),
            new((this.ServerUrlInput = new ServerUrlInput(this.OnAutoDiscoverClick)).Row),
            new((this.JoinKeyInput = new JoinKeyInput(this.OnCopyJoinKeyClick)).Row),

            (this.LogDisplay = new PatchLogDisplay()).StackItem,
            new((this.ProgressBars = new PatchProgressBars()).Row),

            this.PatchButton = new Button(this.OnPatchButtonClick) { Text = "Apply Changes!" },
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
}