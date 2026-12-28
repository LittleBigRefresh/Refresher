using Eto.Forms;

namespace Refresher.UI.Items;

public class EnableJoinKeyInput : ITableRowWrapper
{
    public TableRow Row => this.LabelRow.Row;
    public LabelledRow LabelRow { get; set; }
    public CheckBox Input { get; set; }

    public EnableJoinKeyInput()
    {
        this.Input = new CheckBox {};
        
        this.LabelRow = new(this.Input, "Enable Join Key (Not Reccommended)", 
            "Enable or disable the join key");
    }
}