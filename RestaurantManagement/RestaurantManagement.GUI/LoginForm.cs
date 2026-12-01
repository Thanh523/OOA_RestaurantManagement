using System.Data.Common;
using RestaurantManagement.BUS;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI;

public sealed class LoginForm : Form
{
    private readonly ManagerAuthenticationService _authenticationService;
    private readonly string _connectionString;
    private readonly TextBox _usernameTextBox = new();
    private readonly TextBox _passwordTextBox = new();
    private readonly Button _loginButton = new();
    private readonly Label _statusLabel = new();

    public LoginForm(
        ManagerAuthenticationService authenticationService,
        string connectionString)
    {
        _authenticationService = authenticationService;
        _connectionString = connectionString;
        Text = "Đăng nhập | Restaurant Management";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        MinimumSize = new Size(760, 520);
        ClientSize = new Size(980, 640);
        BackColor = Color.FromArgb(245, 246, 248);
        Font = new Font("Segoe UI", 10F);

        BuildLayout();
    }

    private void BuildLayout()
    {
        var card = new Panel
        {
            Size = new Size(390, 370),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        var heading = new Label
        {
            Text = "Hệ thống quản lý",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(35, 48, 65),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 23),
            Size = new Size(340, 30)
        };
        var subtitle = new Label
        {
            Text = "Đăng nhập để truy cập hệ thống",
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.FromArgb(112, 124, 139),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(24, 54),
            Size = new Size(340, 22)
        };
        var usernameLabel = CreateFieldLabel("Tên đăng nhập", 94);
        _usernameTextBox.Location = new Point(24, 116);
        _usernameTextBox.Size = new Size(340, 32);
        _usernameTextBox.MaxLength = 50;
        _usernameTextBox.PlaceholderText = "Nhập tên đăng nhập";
        var passwordLabel = CreateFieldLabel("Mật khẩu", 164);
        _passwordTextBox.Location = new Point(24, 186);
        _passwordTextBox.Size = new Size(340, 32);
        _passwordTextBox.UseSystemPasswordChar = true;
        _passwordTextBox.PlaceholderText = "Nhập mật khẩu";

        _loginButton.Text = "Đăng nhập";
        _loginButton.Location = new Point(24, 245);
        _loginButton.Size = new Size(340, 38);
        _loginButton.FlatStyle = FlatStyle.Flat;
        _loginButton.FlatAppearance.BorderSize = 0;
        _loginButton.BackColor = Color.FromArgb(51, 65, 85);
        _loginButton.ForeColor = Color.White;
        _loginButton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _loginButton.Cursor = Cursors.Hand;
        _loginButton.Click += LoginButton_Click;

        _statusLabel.Location = new Point(24, 289);
        _statusLabel.Size = new Size(340, 45);
        _statusLabel.ForeColor = Color.FromArgb(190, 55, 55);
        _statusLabel.TextAlign = ContentAlignment.MiddleCenter;

        card.Controls.AddRange(
        [
            heading,
            subtitle,
            usernameLabel,
            _usernameTextBox,
            passwordLabel,
            _passwordTextBox,
            _loginButton,
            _statusLabel
        ]);
        var note = new Label
        {
            Text = "Nếu chưa có tài khoản, vui lòng liên hệ quản trị viên.",
            Font = new Font("Segoe UI", 8F),
            ForeColor = Color.FromArgb(112, 124, 139),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(460, 24)
        };
        Controls.Add(card);
        Controls.Add(note);

        void PositionLoginCard()
        {
            card.Location = new Point(
                (ClientSize.Width - card.Width) / 2,
                (ClientSize.Height - card.Height) / 2 - 12);
            note.Location = new Point(
                (ClientSize.Width - note.Width) / 2,
                card.Bottom + 8);
        }

        Resize += (_, _) => PositionLoginCard();
        PositionLoginCard();

        AcceptButton = _loginButton;
    }

    private static Label CreateFieldLabel(string text, int top) =>
        new()
        {
            Text = text,
            Font = new Font("Segoe UI", 8.5F),
            ForeColor = Color.FromArgb(55, 68, 84),
            AutoSize = true,
            Location = new Point(24, top)
        };

    private async void LoginButton_Click(object? sender, EventArgs e)
    {
        _statusLabel.Text = string.Empty;
        var username = _usernameTextBox.Text.Trim();
        var password = _passwordTextBox.Text;

        if (username.Length == 0 || password.Length == 0)
        {
            _statusLabel.Text = "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu.";
            return;
        }

        SetBusy(true);
        try
        {
            var manager = await _authenticationService.LoginAsync(username, password);
            if (manager is null)
            {
                _statusLabel.Text = "Tên đăng nhập hoặc mật khẩu không chính xác.";
                return;
            }

            using var tableManagement = new DiningTableManagementForm(_connectionString, manager);
            Hide();
            tableManagement.ShowDialog(this);
            Show();
            _passwordTextBox.Clear();
            _usernameTextBox.Focus();
        }
        catch (DbException exception)
        {
            _statusLabel.Text =
                $"Không thể kết nối cơ sở dữ liệu. Kiểm tra SQL Server và cấu hình kết nối.\n{exception.Message}";
        }
        catch (InvalidOperationException exception)
        {
            _statusLabel.Text = exception.Message;
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetBusy(bool isBusy)
    {
        _usernameTextBox.Enabled = !isBusy;
        _passwordTextBox.Enabled = !isBusy;
        _loginButton.Enabled = !isBusy;
        _loginButton.Text = isBusy ? "ĐANG KIỂM TRA..." : "ĐĂNG NHẬP";
        UseWaitCursor = isBusy;
    }
}
