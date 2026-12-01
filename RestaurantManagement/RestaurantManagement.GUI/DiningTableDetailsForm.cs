using RestaurantManagement.DAL;

namespace RestaurantManagement.GUI;

internal sealed class DiningTableDetailsForm : Form
{
    public DiningTableDetailsForm(BanAn table)
    {
        Text = $"Chi tiết bàn {table.MaBan}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(480, 340);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5F);

        Controls.Add(new Label
        {
            Text = $"Chi tiết bàn {table.MaBan}",
            Font = new Font("Segoe UI", 18F, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 52, 70),
            AutoSize = true,
            Location = new Point(28, 22)
        });
        Controls.Add(new Label
        {
            Text = "Thông tin hiện tại của bàn ăn trong hệ thống.",
            ForeColor = Color.FromArgb(113, 124, 141),
            AutoSize = true,
            Location = new Point(30, 59)
        });

        var information = new Panel
        {
            Location = new Point(28, 94),
            Size = new Size(424, 154),
            BackColor = Color.FromArgb(247, 249, 252),
            Padding = new Padding(18)
        };
        AddInformationRow(information, "Mã bàn", table.MaBan, 15);
        AddInformationRow(information, "Khu vực", table.KhuVuc, 47);
        AddInformationRow(information, "Sức chứa", $"{table.SucChua} người", 79);
        AddInformationRow(information, "Trạng thái", table.TrangThaiBan, 111);
        Controls.Add(information);

        var closeButton = CreateButton("Đóng", 166, 278, Color.White, Color.FromArgb(55, 68, 84));
        closeButton.DialogResult = DialogResult.Cancel;
        var editButton = CreateButton(
            "Chỉnh sửa",
            260,
            278,
            Color.White,
            Color.FromArgb(42, 88, 160));
        editButton.DialogResult = DialogResult.Yes;
        var statusButton = CreateButton(
            "Đổi trạng thái",
            354,
            278,
            Color.FromArgb(42, 88, 160),
            Color.White);
        statusButton.DialogResult = DialogResult.Retry;
        statusButton.Width = 98;
        Controls.AddRange([closeButton, editButton, statusButton]);
        AcceptButton = closeButton;
        CancelButton = closeButton;
    }

    private static void AddInformationRow(Panel parent, string label, string value, int top)
    {
        parent.Controls.Add(new Label
        {
            Text = label,
            Location = new Point(16, top),
            Size = new Size(130, 24),
            ForeColor = Color.FromArgb(113, 124, 141),
            TextAlign = ContentAlignment.MiddleLeft
        });
        parent.Controls.Add(new Label
        {
            Text = value,
            Location = new Point(150, top),
            Size = new Size(230, 24),
            ForeColor = Color.FromArgb(41, 52, 70),
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        });
    }

    private static Button CreateButton(string text, int left, int top, Color backColor, Color foreColor)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(left, top),
            Size = new Size(86, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = foreColor,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(216, 222, 231);
        button.FlatAppearance.BorderSize = backColor == Color.White ? 1 : 0;
        return button;
    }
}
