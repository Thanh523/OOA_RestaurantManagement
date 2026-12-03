using System.Data.Common;
using System.Globalization;
using RestaurantManagement.DAL;

namespace RestaurantManagement.GUI;

internal sealed class DiningTableEditorForm : Form
{
    private readonly Func<BanAn, Task<bool>> _saveAsync;
    private readonly BanAn? _originalTable;
    private readonly TextBox _codeTextBox = new();
    private readonly ComboBox _areaInput = new();
    private readonly TextBox _capacityInput = new();
    private readonly ComboBox _statusInput = new();
    private readonly Label _codeError = CreateErrorLabel();
    private readonly Label _areaError = CreateErrorLabel();
    private readonly Label _capacityError = CreateErrorLabel();
    private readonly Label _formError = CreateErrorLabel();
    private int _capacityValue;

    public BanAn Table => new(
        _codeTextBox.Text.Trim(),
        _areaInput.Text.Trim(),
        _capacityValue,
        _statusInput.SelectedItem?.ToString() ?? string.Empty);

    public DiningTableEditorForm(
        Func<BanAn, Task<bool>> saveAsync,
        BanAn? table = null,
        IEnumerable<string>? areas = null)
    {
        _saveAsync = saveAsync;
        _originalTable = table;
        Text = table is null ? "Thêm bàn ăn mới" : $"Chỉnh sửa bàn {table.MaBan}";
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(520, 520);
        Font = new Font("Segoe UI", 9.5F);
        BackColor = Color.White;

        BuildLayout(table, areas);
    }

    private void BuildLayout(BanAn? table, IEnumerable<string>? areas)
    {
        var title = new Label
        {
            Text = table is null ? "Thêm bàn ăn mới" : $"Chỉnh sửa bàn {table.MaBan}",
            Font = new Font("Segoe UI", 19F, FontStyle.Bold),
            ForeColor = Color.FromArgb(41, 52, 70),
            AutoSize = true,
            Location = new Point(32, 22)
        };
        var subtitle = new Label
        {
            Text = "Các trường có dấu * là bắt buộc.",
            ForeColor = Color.FromArgb(113, 124, 141),
            AutoSize = true,
            Location = new Point(35, 60)
        };

        AddField("Mã bàn *", 88, _codeTextBox);
        _codeTextBox.MaxLength = 20;
        _codeTextBox.Text = table?.MaBan ?? string.Empty;
        _codeTextBox.PlaceholderText = "Ví dụ: B09";
        AddErrorLabel(_codeError, 146);

        AddField("Khu vực *", 161, _areaInput);
        _areaInput.DropDownStyle = ComboBoxStyle.DropDown;
        _areaInput.MaxLength = 50;
        if (areas is not null)
        {
            _areaInput.Items.AddRange(areas
                .Where(area => !string.IsNullOrWhiteSpace(area))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Cast<object>()
                .ToArray());
        }

        _areaInput.Text = table?.KhuVuc ?? string.Empty;
        AddErrorLabel(_areaError, 219);

        AddField("Sức chứa *", 234, _capacityInput);
        _capacityInput.MaxLength = 10;
        _capacityInput.Text = table?.SucChua.ToString(CultureInfo.InvariantCulture) ?? "4";
        _capacityInput.PlaceholderText = "Ví dụ: 4";
        AddErrorLabel(_capacityError, 292);

        AddField("Trạng thái *", 307, _statusInput);
        _statusInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusInput.Items.AddRange(TrangThaiBanOptions.TatCa.Cast<object>().ToArray());
        _statusInput.SelectedItem = table?.TrangThaiBan ?? TrangThaiBanOptions.Trong;

        _formError.Location = new Point(35, 365);
        _formError.Size = new Size(440, 38);
        Controls.Add(_formError);

        Controls.Add(new Label
        {
            Text = "Có thể chọn khu vực đã dùng hoặc nhập khu vực mới.",
            ForeColor = Color.FromArgb(113, 124, 141),
            AutoSize = true,
            Location = new Point(35, 411)
        });

        var cancelButton = CreateButton("Hủy", 322, 462, primary: false);
        cancelButton.DialogResult = DialogResult.Cancel;
        var saveButton = CreateButton(
            table is null ? "Lưu bàn" : "Xác nhận và lưu",
            392,
            462,
            primary: true);
        saveButton.Width = 112;
        saveButton.Click += async (_, _) => await SaveAsync();

        Controls.AddRange([title, subtitle, cancelButton, saveButton]);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
    }

    private async Task SaveAsync()
    {
        ClearErrors();
        if (string.IsNullOrWhiteSpace(_codeTextBox.Text))
        {
            _codeError.Text = "Vui lòng nhập mã bàn.";
            _codeTextBox.BackColor = Color.FromArgb(255, 242, 242);
        }
        else if (_codeTextBox.Text.Trim().Length > 20)
        {
            _codeError.Text = "Mã bàn không được vượt quá 20 ký tự.";
            _codeTextBox.BackColor = Color.FromArgb(255, 242, 242);
        }

        if (string.IsNullOrWhiteSpace(_areaInput.Text))
        {
            _areaError.Text = "Vui lòng nhập khu vực.";
            _areaInput.BackColor = Color.FromArgb(255, 242, 242);
        }
        else if (_areaInput.Text.Trim().Length > 50)
        {
            _areaError.Text = "Khu vực không được vượt quá 50 ký tự.";
            _areaInput.BackColor = Color.FromArgb(255, 242, 242);
        }

        if (!int.TryParse(
                _capacityInput.Text,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out _capacityValue) ||
            _capacityValue <= 0)
        {
            _capacityError.Text = "Sức chứa phải là số nguyên dương.";
            _capacityInput.BackColor = Color.FromArgb(255, 242, 242);
        }

        if (_codeError.Text.Length > 0 ||
            _areaError.Text.Length > 0 ||
            _capacityError.Text.Length > 0)
        {
            if (_codeError.Text.Length > 0)
            {
                _codeTextBox.Focus();
            }
            else if (_areaError.Text.Length > 0)
            {
                _areaInput.Focus();
            }
            else
            {
                _capacityInput.Focus();
                _capacityInput.SelectAll();
            }

            return;
        }

        if (_originalTable is not null && IsInUseStatus(_originalTable.TrangThaiBan))
        {
            var answer = MessageBox.Show(
                this,
                "Bàn đang trong sử dụng bạn có muốn tiếp tục thay đổi không?",
                "Xác nhận thay đổi bàn",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }
        }

        try
        {
            if (!await _saveAsync(Table))
            {
                _formError.Text = "Bàn không còn tồn tại. Vui lòng kiểm tra lại.";
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException exception)
        {
            if (exception.Message.StartsWith("Mã bàn", StringComparison.Ordinal))
            {
                _codeError.Text = exception.Message;
                _codeTextBox.BackColor = Color.FromArgb(255, 242, 242);
                _codeTextBox.Focus();
                _codeTextBox.SelectAll();
            }
            else if (exception.Message.StartsWith("Khu vực", StringComparison.Ordinal))
            {
                _areaError.Text = exception.Message;
                _areaInput.BackColor = Color.FromArgb(255, 242, 242);
                _areaInput.Focus();
            }
            else if (exception.Message.StartsWith("Sức chứa", StringComparison.Ordinal))
            {
                _capacityError.Text = exception.Message;
                _capacityInput.BackColor = Color.FromArgb(255, 242, 242);
                _capacityInput.Focus();
                _capacityInput.SelectAll();
            }
            else
            {
                _formError.Text = exception.Message;
            }
        }
        catch (DbException exception)
        {
            _formError.Text = $"Không thể lưu bàn: {exception.Message}";
        }
    }

    private static bool IsInUseStatus(string status) =>
        string.Equals(status, "Đã đặt", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "Đang phục vụ", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(status, "Đang sử dụng", StringComparison.OrdinalIgnoreCase);

    private void ClearErrors()
    {
        _codeError.Text = string.Empty;
        _areaError.Text = string.Empty;
        _capacityError.Text = string.Empty;
        _formError.Text = string.Empty;
        _codeTextBox.BackColor = Color.White;
        _areaInput.BackColor = Color.White;
        _capacityInput.BackColor = Color.White;
    }

    private void AddField(string labelText, int top, Control control)
    {
        Controls.Add(new Label
        {
            Text = labelText,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(55, 68, 84),
            Location = new Point(35, top),
            Size = new Size(440, 21)
        });

        control.Location = new Point(35, top + 23);
        control.Size = new Size(440, 30);
        control.Font = new Font("Segoe UI", 9.5F);
        control.BackColor = Color.White;
        Controls.Add(control);
    }

    private void AddErrorLabel(Label label, int top)
    {
        label.Location = new Point(35, top);
        label.Size = new Size(440, 18);
        Controls.Add(label);
    }

    private static Label CreateErrorLabel() =>
        new()
        {
            ForeColor = Color.FromArgb(190, 55, 55),
            Font = new Font("Segoe UI", 8F)
        };

    private static Button CreateButton(string text, int left, int top, bool primary)
    {
        var button = new Button
        {
            Text = text,
            Location = new Point(left, top),
            Size = new Size(64, 34),
            FlatStyle = FlatStyle.Flat,
            BackColor = primary ? Color.FromArgb(42, 88, 160) : Color.White,
            ForeColor = primary ? Color.White : Color.FromArgb(55, 68, 84),
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(216, 222, 231);
        button.FlatAppearance.BorderSize = primary ? 0 : 1;
        return button;
    }
}
