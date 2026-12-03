using System.Data.Common;
using RestaurantManagement.DAL;
using RestaurantManagement.DTO;

namespace RestaurantManagement.GUI;

// Màn hình danh sách và các thao tác quản lý bàn ăn của nhân viên quản lý.
public sealed class DiningTableManagementForm : Form
{
    private static readonly Color Navy = Color.FromArgb(29, 42, 59);
    private static readonly Color Accent = Color.FromArgb(42, 88, 160);
    private static readonly Color TextColor = Color.FromArgb(41, 52, 70);
    private static readonly Color MutedText = Color.FromArgb(113, 124, 141);
    private static readonly Color PageBackground = Color.FromArgb(246, 248, 251);

    private readonly string _connectionString;
    private readonly ManagerProfile _manager;
    private readonly TextBox _codeFilter = new();
    private readonly ComboBox _areaFilter = new();
    private readonly ComboBox _statusFilter = new();
    private readonly DataGridView _tableGrid = new();
    private readonly Panel _emptyStatePanel = new();
    private readonly Label _resultLabel = new();
    private readonly Dictionary<string, Button> _statusCards = new(StringComparer.Ordinal);

    // Nhận lớp nghiệp vụ và người dùng hiện tại; tải dữ liệu khi form được nạp.
    public DiningTableManagementForm(string connectionString, ManagerProfile manager)
    {
        _connectionString = connectionString;
        _manager = manager;
        Text = "Quản lý bàn ăn";
        StartPosition = FormStartPosition.CenterParent;
        MinimumSize = new Size(1080, 680);
        Size = new Size(1280, 790);
        BackColor = PageBackground;
        Font = new Font("Segoe UI", 9.5F);

        BuildLayout();
        Load += async (_, _) =>
        {
            await LoadAreaOptionsAsync();
            await RefreshTablesAsync();
        };
    }

    // Ghép thanh điều hướng, thanh trên cùng và vùng nội dung chính.
    private void BuildLayout()
    {
        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = PageBackground,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 205));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var sidebar = BuildSidebar();
        shell.Controls.Add(sidebar, 0, 0);
        shell.SetRowSpan(sidebar, 2);
        shell.Controls.Add(BuildTopBar(), 1, 0);
        shell.Controls.Add(BuildMainContent(), 1, 1);
        Controls.Add(shell);
    }

    // Tạo thanh điều hướng và hiển thị thông tin quản lý đang đăng nhập.
    private Control BuildSidebar()
    {
        var sidebar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Navy,
            ColumnCount = 1,
            RowCount = 4,
            Margin = Padding.Empty
        };
        sidebar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 106));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        sidebar.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));

        var brand = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 20, 12, 12)
        };
        brand.Controls.Add(new Label
        {
            Text = "RM",
            BackColor = Color.FromArgb(224, 145, 75),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(42, 42),
            Location = new Point(18, 22)
        });
        brand.Controls.Add(new Label
        {
            Text = "HỆ THỐNG\nQUẢN LÝ",
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(70, 25)
        });
        sidebar.Controls.Add(brand, 0, 0);

        var sectionLabel = new Label
        {
            Text = "ĐIỀU HƯỚNG",
            ForeColor = Color.FromArgb(151, 165, 184),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            Padding = new Padding(20, 8, 0, 0)
        };
        sidebar.Controls.Add(sectionLabel, 0, 1);

        var navigation = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Navy,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = Padding.Empty,
            Margin = Padding.Empty
        };
        var tablesButton = CreateSidebarButton("Quản lý bàn ăn", selected: true);
        tablesButton.Click += async (_, _) => await RefreshTablesAsync();
        navigation.Controls.Add(tablesButton);
        sidebar.Controls.Add(navigation, 0, 2);

        var userPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18, 14, 12, 8),
            BackColor = Color.FromArgb(24, 36, 52)
        };
        userPanel.Controls.Add(new Label
        {
            Text = $"Đang đăng nhập\n{_manager.FullName} · {_manager.Role}",
            ForeColor = Color.FromArgb(218, 226, 236),
            Font = new Font("Segoe UI", 8.5F),
            Dock = DockStyle.Fill
        });
        sidebar.Controls.Add(userPanel, 0, 3);

        return sidebar;
    }

    // Tạo breadcrumb, vai trò người dùng và nút đăng xuất.
    private Control BuildTopBar()
    {
        var topBar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(26, 0, 24, 0)
        };
        topBar.Controls.Add(new Label
        {
            Text = "Nhà hàng  /  Quản lý bàn ăn",
            ForeColor = MutedText,
            AutoSize = true,
            Location = new Point(26, 20)
        });
        var logoutButton = CreateSecondaryButton("Đăng xuất");
        logoutButton.Size = new Size(88, 30);
        logoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        logoutButton.Click += (_, _) =>
        {
            DialogResult = DialogResult.Abort;
            Close();
        };
        topBar.Controls.Add(logoutButton);

        var roleLabel = new Label
        {
            Text = $"Vai trò: {_manager.Role}",
            ForeColor = TextColor,
            AutoSize = true,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        topBar.Controls.Add(roleLabel);
        void PositionRoleLabel()
        {
            // Giữ nút đăng xuất và vai trò sát mép phải khi kích thước form thay đổi.
            logoutButton.Location = new Point(
                Math.Max(26, topBar.ClientSize.Width - logoutButton.Width - 24),
                13);
            roleLabel.Location = new Point(
                Math.Max(26, logoutButton.Left - roleLabel.Width - 20),
                20);
        }

        topBar.Resize += (_, _) => PositionRoleLabel();
        PositionRoleLabel();
        return topBar;
    }

    // Sắp xếp tiêu đề, thẻ trạng thái, bộ lọc, bảng dữ liệu và chân trang.
    private Control BuildMainContent()
    {
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(26, 19, 26, 16),
            ColumnCount = 1,
            RowCount = 5,
            BackColor = PageBackground
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        layout.Controls.Add(BuildPageHeading(), 0, 0);
        layout.Controls.Add(BuildStatusCards(), 0, 1);
        layout.Controls.Add(BuildFilters(), 0, 2);
        layout.Controls.Add(BuildTableGrid(), 0, 3);
        layout.Controls.Add(BuildFooter(), 0, 4);
        return layout;
    }

    // Hiển thị tiêu đề trang và nút mở chức năng thêm bàn.
    private Control BuildPageHeading()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        panel.Controls.Add(new Label
        {
            Text = "Quản lý bàn ăn",
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = TextColor,
            AutoSize = true,
            Location = new Point(0, 1)
        });
        panel.Controls.Add(new Label
        {
            Text = "Xem danh sách, cập nhật thông tin và trạng thái bàn ăn.",
            ForeColor = MutedText,
            AutoSize = true,
            Location = new Point(2, 41)
        });

        var addButton = CreatePrimaryButton("+  Thêm bàn mới");
        addButton.Size = new Size(150, 38);
        addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addButton.Location = new Point(Math.Max(0, panel.Width - 150), 14);
        addButton.Click += async (_, _) => await AddTableAsync();
        panel.Resize += (_, _) =>
            addButton.Location = new Point(Math.Max(0, panel.ClientSize.Width - addButton.Width), 14);
        panel.Controls.Add(addButton);
        return panel;
    }

    // Tạo các thẻ lọc nhanh theo trạng thái bàn.
    private Control BuildStatusCards()
    {
        var cards = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = false,
            AutoScroll = true,
            BackColor = PageBackground,
            Padding = new Padding(0, 5, 0, 4)
        };

        AddStatusCard(cards, string.Empty, "Tất cả");
        foreach (var status in TrangThaiBanOptions.TatCa)
        {
            AddStatusCard(cards, status, status);
        }

        return cards;
    }

    // Thẻ trạng thái vừa hiển thị số lượng, vừa chọn trạng thái để lọc danh sách.
    private void AddStatusCard(FlowLayoutPanel parent, string status, string label)
    {
        var button = new Button
        {
            Text = $"{label}  0",
            Tag = status,
            Size = new Size(145, 52),
            Margin = new Padding(0, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = TextColor,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(224, 229, 236);
        button.Click += async (_, _) =>
        {
            _statusFilter.SelectedItem = string.IsNullOrEmpty(status) ? "Tất cả" : status;
            UpdateStatusCardSelection();
            await RefreshTablesAsync();
        };
        _statusCards.Add(status, button);
        parent.Controls.Add(button);
    }

    // Tạo các trường tìm kiếm và gắn sự kiện tìm kiếm/đặt lại.
    private Control BuildFilters()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(14, 9, 14, 8)
        };

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 2,
            BackColor = Color.White
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 25));
        fields.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        fields.Controls.Add(CreateFilterLabel("Mã bàn"), 0, 0);
        fields.Controls.Add(CreateFilterLabel("Khu vực"), 1, 0);
        fields.Controls.Add(CreateFilterLabel("Trạng thái"), 2, 0);
        ConfigureFilterTextBox(_codeFilter, "Nhập mã bàn");
        _areaFilter.Dock = DockStyle.Fill;
        _areaFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _areaFilter.Items.Add("Tất cả khu vực");
        _areaFilter.SelectedIndex = 0;
        StyleFilterControl(_areaFilter);
        _statusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _statusFilter.Items.Add("Tất cả");
        _statusFilter.Items.AddRange(TrangThaiBanOptions.TatCa.Cast<object>().ToArray());
        _statusFilter.SelectedIndex = 0;
        StyleFilterControl(_statusFilter);
        fields.Controls.Add(_codeFilter, 0, 1);
        fields.Controls.Add(_areaFilter, 1, 1);
        fields.Controls.Add(_statusFilter, 2, 1);

        var searchButton = CreatePrimaryButton("Tìm kiếm");
        searchButton.Dock = DockStyle.Fill;
        searchButton.Margin = new Padding(8, 0, 4, 0);
        searchButton.Click += async (_, _) => await RefreshTablesAsync();
        var resetButton = CreateSecondaryButton("Đặt lại");
        resetButton.Dock = DockStyle.Fill;
        resetButton.Margin = new Padding(4, 0, 0, 0);
        resetButton.Click += async (_, _) => await ResetFiltersAsync();
        fields.Controls.Add(searchButton, 3, 1);
        fields.Controls.Add(resetButton, 4, 1);

        _codeFilter.KeyDown += async (_, e) => await SearchOnEnterAsync(e);
        _statusFilter.SelectedIndexChanged += (_, _) => UpdateStatusCardSelection();
        panel.Controls.Add(fields);
        return panel;
    }

    // Cấu hình bảng chỉ đọc; các nút thao tác nằm ở từng dòng dữ liệu.
    private Control BuildTableGrid()
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Padding = new Padding(8)
        };

        _tableGrid.Dock = DockStyle.Fill;
        _tableGrid.ReadOnly = true;
        _tableGrid.AllowUserToAddRows = false;
        _tableGrid.AllowUserToDeleteRows = false;
        _tableGrid.AllowUserToResizeRows = false;
        _tableGrid.MultiSelect = false;
        _tableGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _tableGrid.AutoGenerateColumns = false;
        _tableGrid.RowHeadersVisible = false;
        _tableGrid.BackgroundColor = Color.White;
        _tableGrid.BorderStyle = BorderStyle.None;
        _tableGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        _tableGrid.GridColor = Color.FromArgb(235, 238, 243);
        _tableGrid.RowTemplate.Height = 42;
        _tableGrid.ColumnHeadersHeight = 42;
        _tableGrid.EnableHeadersVisualStyles = false;
        _tableGrid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
        _tableGrid.ColumnHeadersDefaultCellStyle.ForeColor = MutedText;
        _tableGrid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        _tableGrid.DefaultCellStyle.ForeColor = TextColor;
        _tableGrid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 240, 252);
        _tableGrid.DefaultCellStyle.SelectionForeColor = TextColor;
        _tableGrid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(251, 252, 254);
        _tableGrid.CellFormatting += FormatStatusCell;
        _tableGrid.CellContentClick += TableGrid_CellContentClick;

        AddTextColumn(nameof(BanAn.MaBan), "Mã bàn", 90);
        AddTextColumn(nameof(BanAn.KhuVuc), "Khu vực", 130);
        _tableGrid.Columns[^1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        AddTextColumn(nameof(BanAn.SucChua), "Sức chứa", 75);
        AddTextColumn(nameof(BanAn.TrangThaiBan), "Trạng thái", 115);
        AddActionColumn("DetailAction", "Chi tiết", 75);
        AddActionColumn("StatusAction", "Đổi trạng thái", 110);
        AddActionColumn("EditAction", "Chỉnh sửa", 85);
        AddActionColumn("DeleteAction", "Xóa", 60);

        _emptyStatePanel.Dock = DockStyle.Fill;
        _emptyStatePanel.BackColor = Color.White;
        _emptyStatePanel.Visible = false;
        var emptyIcon = new Label
        {
            Text = "⌕",
            Font = new Font("Segoe UI Symbol", 34F),
            ForeColor = Color.FromArgb(156, 166, 180),
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(64, 54)
        };
        var emptyTitle = new Label
        {
            Text = "Không tìm thấy bàn phù hợp",
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = TextColor,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(320, 28)
        };
        var emptyDescription = new Label
        {
            Text = "Thử thay đổi từ khóa hoặc xóa bộ lọc để xem lại danh sách.",
            Font = new Font("Segoe UI", 9F),
            ForeColor = MutedText,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(390, 40)
        };
        var emptyResetButton = CreateSecondaryButton("Đặt lại bộ lọc");
        emptyResetButton.Size = new Size(125, 34);
        emptyResetButton.Click += async (_, _) => await ResetFiltersAsync();
        _emptyStatePanel.Controls.AddRange(
            [emptyIcon, emptyTitle, emptyDescription, emptyResetButton]);
        void PositionEmptyState()
        {
            emptyIcon.Location = new Point((_emptyStatePanel.ClientSize.Width - emptyIcon.Width) / 2, 35);
            emptyTitle.Location = new Point((_emptyStatePanel.ClientSize.Width - emptyTitle.Width) / 2, 92);
            emptyDescription.Location = new Point(
                (_emptyStatePanel.ClientSize.Width - emptyDescription.Width) / 2,
                124);
            emptyResetButton.Location = new Point(
                (_emptyStatePanel.ClientSize.Width - emptyResetButton.Width) / 2,
                174);
        }

        _emptyStatePanel.Resize += (_, _) => PositionEmptyState();
        PositionEmptyState();
        panel.Controls.Add(_tableGrid);
        panel.Controls.Add(_emptyStatePanel);
        _emptyStatePanel.BringToFront();
        return panel;
    }

    private async Task LoadAreaOptionsAsync()
    {
        try
        {
            var tables = await BanAn.XemDanhSach();
            var areas = tables
                .Select(table => table.KhuVuc)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(area => area, StringComparer.CurrentCultureIgnoreCase)
                .Cast<object>()
                .ToArray();

            _areaFilter.BeginUpdate();
            _areaFilter.Items.AddRange(areas);
            _areaFilter.EndUpdate();
            _areaFilter.SelectedIndex = 0;
        }
        catch (DbException exception)
        {
            ShowDatabaseError("Không thể tải danh sách khu vực.", exception);
        }
    }

    // Hiển thị thông tin kết quả ở cuối vùng nội dung.
    private Control BuildFooter()
    {
        var footer = new Panel { Dock = DockStyle.Fill };
        _resultLabel.Dock = DockStyle.Left;
        _resultLabel.Width = 430;
        _resultLabel.TextAlign = ContentAlignment.MiddleLeft;
        _resultLabel.ForeColor = MutedText;
        footer.Controls.Add(_resultLabel);
        footer.Controls.Add(new Label
        {
            Text = "Dữ liệu bàn ăn",
            Dock = DockStyle.Right,
            Width = 160,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = MutedText
        });
        return footer;
    }

    // Lấy danh sách theo bộ lọc cùng lúc với thống kê trạng thái, sau đó cập nhật giao diện.
    private async Task RefreshTablesAsync()
    {
        var codeFilter = _codeFilter.Text.Trim();
        if (codeFilter.Any(character =>
                !char.IsLetterOrDigit(character) &&
                character != '-' &&
                character != '_'))
        {
            MessageBox.Show(
                this,
                "Mã bàn không hợp lệ. Vui lòng nhập lại chỉ bằng chữ cái, chữ số, dấu gạch ngang (-) hoặc gạch dưới (_).",
                "Mã bàn không hợp lệ",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            _codeFilter.Focus();
            _codeFilter.SelectAll();
            return;
        }

        try
        {
            var status = _statusFilter.SelectedIndex > 0
                ? _statusFilter.SelectedItem?.ToString()
                : null;
            var code = _codeFilter.Text.Trim();
            var area = _areaFilter.SelectedIndex > 0
                ? _areaFilter.SelectedItem?.ToString()
                : null;
            var hasFilters = !string.IsNullOrWhiteSpace(code) ||
                             !string.IsNullOrWhiteSpace(area) ||
                             !string.IsNullOrWhiteSpace(status);
            var tablesTask = hasFilters
                ? BanAn.TimKiemBan(code, area, status)
                : BanAn.XemDanhSach();
            var allTablesTask = hasFilters
                ? BanAn.XemDanhSach()
                : tablesTask;
            await Task.WhenAll(tablesTask, allTablesTask);

            var tables = await tablesTask;
            var counts = (await allTablesTask)
                .GroupBy(table => table.TrangThaiBan, StringComparer.Ordinal)
                .ToDictionary(group => group.Key, group => group.Count(), StringComparer.Ordinal);
            _tableGrid.DataSource = tables.ToList();
            _tableGrid.Visible = tables.Count > 0;
            _emptyStatePanel.Visible = tables.Count == 0;
            if (tables.Count == 0)
            {
                _emptyStatePanel.BringToFront();
            }

            UpdateStatusCardCounts(counts);
            _resultLabel.Text = $"Đang hiển thị {tables.Count} bàn ăn";
            UpdateStatusCardSelection();
        }
        catch (DbException exception)
        {
            ShowDatabaseError("Không thể tải danh sách bàn ăn.", exception);
        }
    }

    private async Task ResetFiltersAsync()
    {
        _codeFilter.Clear();
        _areaFilter.SelectedIndex = 0;
        _statusFilter.SelectedIndex = 0;
        UpdateStatusCardSelection();
        await RefreshTablesAsync();
    }

    // Mở form nhập bàn, chuyển dữ liệu hợp lệ xuống lớp nghiệp vụ rồi tải lại danh sách.
    private async Task AddTableAsync()
    {
        try
        {
            var areas = _areaFilter.Items
                .Cast<string>()
                .Skip(1)
                .ToArray();
            using var editor = new DiningTableEditorForm(
                table => BanAn.ThemBan(table),
                areas: areas);
            if (editor.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await RefreshTablesAsync();
            _resultLabel.Text = "Đã thêm bàn thành công.";
        }
        catch (ArgumentException exception)
        {
            ShowValidationError(exception);
        }
        catch (DbException exception)
        {
            ShowDatabaseError("Không thể thêm bàn. Hãy kiểm tra mã bàn có bị trùng không.", exception);
        }
    }

    // Mở form với dữ liệu bàn đã chọn và lưu thay đổi qua lớp nghiệp vụ.
    private async Task EditTableAsync(BanAn table)
    {
        try
        {
            var tables = await BanAn.XemDanhSach();
            using var editor = new DiningTableEditorForm(
                updatedTable => BanAn.SuaThongTinBan(table.MaBan, updatedTable),
                table,
                tables.Select(item => item.KhuVuc).Distinct(StringComparer.OrdinalIgnoreCase));
            if (editor.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await RefreshTablesAsync();
            _resultLabel.Text = "Đã cập nhật thông tin bàn.";
        }
        catch (ArgumentException exception)
        {
            ShowValidationError(exception);
        }
        catch (DbException exception)
        {
            ShowDatabaseError("Không thể cập nhật bàn.", exception);
        }
    }

    // Chỉ cập nhật trạng thái của bàn đã chọn.
    private async Task ChangeStatusAsync(BanAn table)
    {
        using var statusForm = new DiningTableStatusForm(table.TrangThaiBan);
        if (statusForm.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            if (await BanAn.CapNhatTrangThaiBan(
                    table.MaBan,
                    statusForm.SelectedStatus))
            {
                await RefreshTablesAsync();
                _resultLabel.Text = "Đã cập nhật trạng thái bàn.";
            }
            else
            {
                await RefreshTablesAsync();
            }
        }
        catch (ArgumentException exception)
        {
            ShowValidationError(exception);
        }
        catch (DbException exception)
        {
            ShowDatabaseError("Không thể cập nhật trạng thái bàn.", exception);
        }
    }

    // Yêu cầu xác nhận trước khi xóa; lớp nghiệp vụ/database kiểm tra điều kiện xóa.
    private async Task DeleteTableAsync(BanAn table)
    {
        using var confirmation = new DiningTableDeleteForm(table);
        if (confirmation.ShowDialog(this) != DialogResult.Yes)
        {
            return;
        }

        try
        {
            if (await BanAn.XoaBan(table.MaBan))
            {
                await RefreshTablesAsync();
                _resultLabel.Text = "Đã xóa bàn thành công.";
            }
            else
            {
                await RefreshTablesAsync();
            }
        }
        catch (InvalidOperationException exception)
        {
            using var blockedMessage = new DiningTableDeleteForm(table, exception.Message);
            blockedMessage.ShowDialog(this);
        }
        catch (DbException exception)
        {
            ShowDatabaseError(
                "Không thể xóa bàn. Bàn có thể đang được dữ liệu khác sử dụng.",
                exception);
        }
    }

    // Điều hướng lần nhấn nút trên dòng đến đúng thao tác với bàn đó.
    private async void TableGrid_CellContentClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 ||
            e.ColumnIndex < 0 ||
            _tableGrid.Rows[e.RowIndex].DataBoundItem is not BanAn table)
        {
            return;
        }

        switch (_tableGrid.Columns[e.ColumnIndex].Name)
        {
            case "DetailAction":
                await ShowDetailsAsync(table);
                break;
            case "StatusAction":
                await ChangeStatusAsync(table);
                break;
            case "EditAction":
                await EditTableAsync(table);
                break;
            case "DeleteAction":
                await DeleteTableAsync(table);
                break;
        }
    }

    private async Task ShowDetailsAsync(BanAn table)
    {
        using var details = new DiningTableDetailsForm(table);
        switch (details.ShowDialog(this))
        {
            case DialogResult.Yes:
                await EditTableAsync(table);
                break;
            case DialogResult.Retry:
                await ChangeStatusAsync(table);
                break;
        }
    }

    // Đồng bộ số bàn trên từng thẻ trạng thái từ kết quả truy vấn database.
    private void UpdateStatusCardCounts(IReadOnlyDictionary<string, int> counts)
    {
        var total = counts.Values.Sum();
        _statusCards[string.Empty].Text = $"Tất cả  {total}";
        foreach (var status in TrangThaiBanOptions.TatCa)
        {
            var count = counts.TryGetValue(status, out var value) ? value : 0;
            _statusCards[status].Text = $"{status}  {count}";
        }
    }

    // Đánh dấu thẻ đang lọc để người dùng nhận biết trạng thái được chọn.
    private void UpdateStatusCardSelection()
    {
        if (_statusCards.Count == 0)
        {
            return;
        }

        var selectedStatus = _statusFilter.SelectedIndex > 0
            ? _statusFilter.SelectedItem?.ToString()
            : string.Empty;

        foreach (var (status, button) in _statusCards)
        {
            var selected = string.Equals(status, selectedStatus, StringComparison.Ordinal);
            button.BackColor = selected ? Color.FromArgb(232, 240, 252) : Color.White;
            button.ForeColor = selected ? Accent : TextColor;
            button.FlatAppearance.BorderColor = selected
                ? Color.FromArgb(153, 183, 226)
                : Color.FromArgb(224, 229, 236);
        }
    }

    // Cho phép nhấn Enter trong ô lọc để thực hiện tìm kiếm.
    private async Task SearchOnEnterAsync(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await RefreshTablesAsync();
        }
    }

    // Tạo cột văn bản liên kết với một thuộc tính trong DTO bàn ăn.
    private void AddTextColumn(string propertyName, string title, int width)
    {
        _tableGrid.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = propertyName,
            HeaderText = title,
            Width = width,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    // Tạo cột nút thao tác; sự kiện xử lý được tập trung ở TableGrid_CellContentClick.
    private void AddActionColumn(string name, string title, int width)
    {
        _tableGrid.Columns.Add(new DataGridViewButtonColumn
        {
            Name = name,
            HeaderText = title,
            Text = title,
            UseColumnTextForButtonValue = true,
            Width = width,
            FlatStyle = FlatStyle.Flat,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    // Tô màu trạng thái để phân biệt nhanh tình trạng bàn trong bảng.
    private void FormatStatusCell(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (_tableGrid.Columns[e.ColumnIndex].DataPropertyName != nameof(BanAn.TrangThaiBan) ||
            e.Value is not string status)
        {
            return;
        }

        if (e.CellStyle is not { } cellStyle)
        {
            return;
        }

        cellStyle.ForeColor = status switch
        {
            "Trống" => Color.FromArgb(36, 128, 79),
            "Đã đặt" => Color.FromArgb(49, 102, 171),
            "Đang phục vụ" => Color.FromArgb(174, 111, 28),
            _ => Color.FromArgb(100, 105, 117)
        };
        cellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
    }

    // Tạo nhãn dùng trong khu vực bộ lọc.
    private static Label CreateFilterLabel(string text) =>
        new()
        {
            Text = text,
            ForeColor = MutedText,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(4, 0, 4, 2)
        };

    // Thiết lập placeholder và kiểu hiển thị chung cho ô tìm kiếm.
    private static void ConfigureFilterTextBox(TextBox textBox, string placeholder)
    {
        textBox.PlaceholderText = placeholder;
        textBox.Dock = DockStyle.Fill;
        StyleFilterControl(textBox);
    }

    private static bool IsValidTableCodeSearch(string code) =>
        code.Length <= 20 &&
        code.All(character =>
            char.IsLetterOrDigit(character) ||
            character == '-');

    // Dùng chung màu sắc, font và khoảng cách cho các control bộ lọc.
    private static void StyleFilterControl(Control control)
    {
        control.Margin = new Padding(4, 1, 8, 3);
        control.Font = new Font("Segoe UI", 9F);
        control.BackColor = Color.White;
        control.ForeColor = TextColor;
    }

    // Tạo nút điều hướng và làm nổi bật mục đang được chọn.
    private static Button CreateSidebarButton(string text, bool selected)
    {
        var button = new Button
        {
            Text = $"●   {text}",
            Height = 43,
            Width = 205,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(19, 0, 0, 0),
            BackColor = selected ? Accent : Navy,
            ForeColor = Color.White,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    // Kiểu nút dùng cho thao tác chính như thêm mới hoặc tìm kiếm.
    private static Button CreatePrimaryButton(string text)
    {
        var button = new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = Accent,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        return button;
    }

    // Kiểu nút phụ dùng cho hủy, đặt lại hoặc đăng xuất.
    private static Button CreateSecondaryButton(string text)
    {
        var button = new Button
        {
            Text = text,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = TextColor,
            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(216, 222, 231);
        return button;
    }

    // Dùng chung hộp cảnh báo cho dữ liệu không vượt qua kiểm tra nghiệp vụ.
    private void ShowValidationError(ArgumentException exception)
    {
        MessageBox.Show(
            this,
            exception.Message,
            "Thông tin bàn chưa hợp lệ",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    // Hiển thị thông báo thao tác thất bại kèm chi tiết lỗi SQL Server.
    private void ShowDatabaseError(string message, DbException exception)
    {
        MessageBox.Show(
            this,
            $"{message}\n\nChi tiết: {exception.Message}",
            "Lỗi cơ sở dữ liệu",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
