using RestaurantManagement.DAL;

namespace RestaurantManagement.GUI;

internal sealed class DiningTableDeleteForm : Form
{
    public DiningTableDeleteForm(BanAn table, string? blockedReason = null)
    {
        var isBlocked = !string.IsNullOrWhiteSpace(blockedReason);
        Text = isBlocked ? $"Không thể xóa bàn {table.MaBan}" : "Xác nhận xóa bàn";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(480, isBlocked ? 280 : 340);
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9.5F);

        Controls.Add(new Label
        {
            Text = isBlocked ? $"Không thể xóa bàn {table.MaBan}" : "Xác nhận xóa bàn",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 52, 70),
            AutoSize = true,
            Location = new Point(28, 22)
        });

        if (isBlocked)
        {
            Controls.Add(new Label
            {
                Text = blockedReason,
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.FromArgb(83, 94, 109),
                Location = new Point(30, 78),
                Size = new Size(420, 108)
            });

            var closeButton = CreateButton("Đóng", 358, 215, Color.FromArgb(42, 88, 160), Color.White);
            closeButton.DialogResult = DialogResult.OK;
            Controls.Add(closeButton);
            AcceptButton = closeButton;
            return;
        }

        Controls.Add(new Label
        {
            Text = "Bạn có chắc chắn muốn xóa bàn này khỏi danh sách?",
            ForeColor = Color.FromArgb(113, 124, 141),
            AutoSize = true,
            Location = new Point(30, 60)
        });

        var summary = new Panel
        {
            Location = new Point(28, 96),
            Size = new Size(424, 112),
            BackColor = Color.FromArgb(247, 249, 252)
        };
        AddInformationRow(summary, "Mã bàn", table.MaBan, 14);
        AddInformationRow(summary, "Khu vực", table.KhuVuc, 44);
        AddInformationRow(summary, "Trạng thái", table.TrangThaiBan, 74);
        Controls.Add(summary);
        Controls.Add(new Label
        {
            Text = "Chỉ có thể xóa bàn đang ở trạng thái Trống.",
            ForeColor = Color.FromArgb(174, 87, 45),
            AutoSize = true,
            Location = new Point(30, 220)
        });

        var cancelButton = CreateButton("Hủy", 260, 275, Color.White, Color.FromArgb(55, 68, 84));
        cancelButton.DialogResult = DialogResult.Cancel;
        var deleteButton = CreateButton("Xóa bàn", 356, 275, Color.FromArgb(187, 55, 55), Color.White);
        deleteButton.DialogResult = DialogResult.Yes;
        deleteButton.Width = 96;
        Controls.AddRange([cancelButton, deleteButton]);
        AcceptButton = cancelButton;
        CancelButton = cancelButton;
    }

    private static void AddInformationRow(Panel parent, string label, string value, int top)
    {
        parent.Controls.Add(new Label
        {
            Text = label,
            Location = new Point(14, top),
            Size = new Size(130, 24),
            ForeColor = Color.FromArgb(113, 124, 141),
            TextAlign = ContentAlignment.MiddleLeft
        });
        parent.Controls.Add(new Label
        {
            Text = value,
            Location = new Point(150, top),
            Size = new Size(250, 24),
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
            Size = new Size(86, 36),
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
