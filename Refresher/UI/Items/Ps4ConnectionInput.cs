using Eto.Drawing;
using Eto.Forms;

namespace Refresher.UI.Items;

public class Ps4ConnectionInput : ITableRowWrapper
{
    public TableRow Row { get; set; }
    public LabelledRow IpLabelRow { get; set; }
    public LabelledRow PortLabelRow { get; set; }
    public TextBox IpInput { get; set; }
    public TextBox PortInput { get; set; }

    public Ps4ConnectionInput(EventHandler<EventArgs> onConnect)
    {
        this.IpLabelRow = new(this.IpInput = new TextBox
        {
            Text = "",
            PlaceholderText = "192.168.1.123"
        }, "PS4 IP Address", "Enter the IP address of your jailbroken PS4 (requires GoldHEN FTP server!)");

        this.PortLabelRow = new(this.PortInput = new TextBox
        {
            Text = "",
            PlaceholderText = "2121"
        }, "PS4 FTP Port", "Enter the FTP port of your jailbroken PS4 (requires GoldHEN FTP server!)",
            new Button(onConnect) { Text = "Connect!" });

        this.Row = new(new StackLayout([
            new(this.IpLabelRow.Row),
            new(this.PortLabelRow.Row),
        ])
        {
            Padding = new Padding(0, 10, 0, 10),
            Spacing = 5,
            HorizontalContentAlignment = HorizontalAlignment.Stretch,
            VerticalContentAlignment = VerticalAlignment.Stretch,
            Size = new Size(-1, -1),
        });
    }
}