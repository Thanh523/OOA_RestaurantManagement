using RestaurantManagement.DAL;

namespace RestaurantManagement.GUI;

// Hộp thoại chọn trạng thái mới cho bàn ăn.
internal sealed class DiningTableStatusForm : Form
{
    private readonly ComboBox _statusInput = new();

    // Trạng thái được chọn để lớp nghiệp vụ lưu.
    public string SelectedStatus => _statusInput.SelectedItem?.ToString() ?? string.Empty;

    // Chọn sẵn trạng thái hiện tại để người dùng thấy giá trị đang lưu.
    public DiningTableStatusForm(string currentStatus)
    {
        Text = "Cập nhật trạng thái bàn";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(460, 270);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.White;

        Controls.Add(new Label
        {
            Text = "Cập nhật trạng thái bàn",
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 52, 70),
            Location = new Point(28, 22),
            AutoSize = true
        });
        Controls.Add(new Label
        {
            Text = "Chọn trạng thái mới cho bàn ăn.",
            ForeColor = Color.FromArgb(113, 124, 141),
            Location = new Point(30, 60),
            AutoSize = true
        });

        _statusInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusInput.Items.AddRange(TrangThaiBanOptions.TatCa.Cast<object>().ToArray());
        _statusInput.SelectedItem = currentStatus;
        _statusInput.Location = new Point(30, 119);
        _statusInput.Size = new Size(400, 34);
        _statusInput.Font = new Font("Segoe UI", 9.5F);
        Controls.Add(_statusInput);

        var saveButton = new Button
        {
            Text = "Cập nhật",
            Location = new Point(334, 207),
            Size = new Size(96, 36),
            DialogResult = DialogResult.OK,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(42, 88, 160),
            ForeColor = Color.White
        };
        saveButton.FlatAppearance.BorderSize = 0;
        saveButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

        var cancelButton = new Button
        {
            Text = "Hủy",
            Location = new Point(230, 207),
            Size = new Size(92, 36),
            DialogResult = DialogResult.Cancel,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = Color.FromArgb(55, 68, 84)
        };
        cancelButton.FlatAppearance.BorderColor = Color.FromArgb(216, 222, 231);

        Controls.AddRange([saveButton, cancelButton]);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }
}
