using Eto.Drawing;
using Eto.Forms;
using Refresher.Core.Patching.Controllers.Legacy;
using Refresher.UI.Items;

namespace Refresher.UI.PatchForms;

public class LegacyRPCS3PatchForm : PipelineForm
{
    protected override Type ControllerType => typeof(LegacyRpcs3PatchController);

    public LegacyRPCS3PatchForm() : this(null)
    {
        
    }
    
    public LegacyRPCS3PatchForm(AutoApplyInformation? autoApply) : base(autoApply)
    {
        // Init and add the GUI components
        this.Content = new StackLayout([
            new((this.LegacyRpcs3ConnectionInput = new LegacyRpcs3ConnectionInput(this.OnConnect)).Row),
            new((this.GamesDropDown = new GameListDropdown()).Row),
            new((this.ServerUrlInput = new ServerUrlInput(this.OnAutoDiscoverClick)).Row),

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
    }
}