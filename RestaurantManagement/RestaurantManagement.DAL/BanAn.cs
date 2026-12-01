using System.Data;
using Microsoft.Data.SqlClient;

namespace RestaurantManagement.DAL;

// Thực thể bàn ăn và các thao tác nghiệp vụ/truy cập dữ liệu liên quan.
public sealed record BanAn(
    string MaBan,
    string KhuVuc,
    int SucChua,
    string TrangThaiBan)
{
    public static IReadOnlyList<string> TrangThaiHopLe { get; } =
    [
        "Trống",
        "Đã đặt",
        "Đang phục vụ",
        "Đang dọn"
    ];

    public static Task<IReadOnlyList<BanAn>> XemDanhSach(
        string connectionString) =>
        TimKiemBan(connectionString);

    public static async Task<BanAn?> XemThongTinBan(
        string connectionString,
        string maBan)
    {
        const string query = """
            SELECT MaBan, KhuVuc, SucChua, TrangThaiBan
            FROM dbo.BanAn
            WHERE MaBan = @MaBan;
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan.Trim();

        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

        return await reader.ReadAsync() ? ReadBanAn(reader) : null;
    }

    public static async Task<bool> ThemBan(
        string connectionString,
        BanAn banAn)
    {
        banAn = ChuanHoaVaKiemTra(banAn);
        if (await XemThongTinBan(connectionString, banAn.MaBan) is not null)
        {
            throw new ArgumentException($"Mã bàn '{banAn.MaBan}' đã tồn tại.");
        }

        const string query = """
            INSERT INTO dbo.BanAn (MaBan, KhuVuc, SucChua, TrangThaiBan)
            VALUES (@MaBan, @KhuVuc, @SucChua, @TrangThaiBan);
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        AddTableParameters(command, banAn);
        await command.ExecuteNonQueryAsync();
        return true;
    }

    public static async Task<bool> SuaThongTinBan(
        string connectionString,
        string maBanGoc,
        BanAn banAn)
    {
        banAn = ChuanHoaVaKiemTra(banAn);
        maBanGoc = maBanGoc.Trim();

        var banAnTrungMa = await XemThongTinBan(connectionString, banAn.MaBan);
        if (banAnTrungMa is not null &&
            !string.Equals(banAnTrungMa.MaBan, maBanGoc, StringComparison.Ordinal))
        {
            throw new ArgumentException($"Mã bàn '{banAn.MaBan}' đã tồn tại.");
        }

        const string query = """
            UPDATE dbo.BanAn
            SET MaBan = @MaBan,
                KhuVuc = @KhuVuc,
                SucChua = @SucChua,
                TrangThaiBan = @TrangThaiBan
            WHERE MaBan = @MaBanGoc;
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        AddTableParameters(command, banAn);
        command.Parameters.Add("@MaBanGoc", SqlDbType.NVarChar, 20).Value = maBanGoc;

        return await command.ExecuteNonQueryAsync() == 1;
    }

    public static async Task<bool> XoaBan(
        string connectionString,
        string maBan)
    {
        maBan = maBan.Trim();

        const string query = """
            DELETE FROM dbo.BanAn
            WHERE MaBan = @MaBan AND TrangThaiBan = @FreeStatus;
            """;

        await using (var connection = CreateConnection(connectionString))
        {
            await connection.OpenAsync();
            await using var command = new SqlCommand(query, connection);
            command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan;
            command.Parameters.Add("@FreeStatus", SqlDbType.NVarChar, 30).Value = TrangThaiHopLe[0];

            if (await command.ExecuteNonQueryAsync() == 1)
            {
                return true;
            }
        }

        var banAnHienTai = await XemThongTinBan(connectionString, maBan);
        if (banAnHienTai is not null && banAnHienTai.TrangThaiBan != TrangThaiHopLe[0])
        {
            throw new InvalidOperationException(
                "Chỉ xóa được bàn đang ở trạng thái Trống. Hãy kiểm tra trạng thái hoặc dữ liệu đang liên kết.");
        }

        return false;
    }

    public static async Task<IReadOnlyList<BanAn>> TimKiemBan(
        string connectionString,
        string? maBan = null,
        string? khuVuc = null,
        string? trangThai = null)
    {
        const string query = """
            SELECT MaBan, KhuVuc, SucChua, TrangThaiBan
            FROM dbo.BanAn
            WHERE (@Code = '' OR MaBan LIKE @CodePattern)
              AND (@Area = '' OR KhuVuc LIKE @AreaPattern)
              AND (@Status = '' OR TrangThaiBan = @Status)
            ORDER BY KhuVuc, MaBan;
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);

        var trimmedCode = maBan?.Trim() ?? string.Empty;
        var trimmedArea = khuVuc?.Trim() ?? string.Empty;
        command.Parameters.Add("@Code", SqlDbType.NVarChar, 20).Value = trimmedCode;
        command.Parameters.Add("@CodePattern", SqlDbType.NVarChar, 22).Value = $"%{trimmedCode}%";
        command.Parameters.Add("@Area", SqlDbType.NVarChar, 50).Value = trimmedArea;
        command.Parameters.Add("@AreaPattern", SqlDbType.NVarChar, 52).Value = $"%{trimmedArea}%";
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = trangThai?.Trim() ?? string.Empty;

        var tables = new List<BanAn>();
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            tables.Add(ReadBanAn(reader));
        }

        return tables;
    }

    public static async Task<bool> CapNhatTrangThaiBan(
        string connectionString,
        string maBan,
        string trangThai)
    {
        trangThai = trangThai.Trim();
        KiemTraTrangThai(trangThai);

        const string query = """
            UPDATE dbo.BanAn
            SET TrangThaiBan = @TrangThaiBan
            WHERE MaBan = @MaBan;
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan.Trim();
        command.Parameters.Add("@TrangThaiBan", SqlDbType.NVarChar, 30).Value = trangThai;

        return await command.ExecuteNonQueryAsync() == 1;
    }

    public static async Task<IReadOnlyDictionary<string, int>> DemSoBanTheoTrangThai(
        string connectionString)
    {
        const string query = """
            SELECT TrangThaiBan, COUNT(*) AS Total
            FROM dbo.BanAn
            GROUP BY TrangThaiBan;
            """;

        await using var connection = CreateConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        while (await reader.ReadAsync())
        {
            counts.Add(reader.GetString(0), reader.GetInt32(1));
        }

        return counts;
    }

    private static BanAn ChuanHoaVaKiemTra(BanAn banAn)
    {
        var maBan = banAn.MaBan.Trim();
        var khuVuc = banAn.KhuVuc.Trim();
        var trangThai = banAn.TrangThaiBan.Trim();

        if (maBan.Length == 0 || maBan.Length > 20)
        {
            throw new ArgumentException("Mã bàn phải có từ 1 đến 20 ký tự.");
        }

        if (khuVuc.Length == 0 || khuVuc.Length > 50)
        {
            throw new ArgumentException("Khu vực phải có từ 1 đến 50 ký tự.");
        }

        if (banAn.SucChua <= 0)
        {
            throw new ArgumentException("Sức chứa phải lớn hơn 0.");
        }

        KiemTraTrangThai(trangThai);
        return new BanAn(maBan, khuVuc, banAn.SucChua, trangThai);
    }

    private static void KiemTraTrangThai(string trangThai)
    {
        if (!TrangThaiHopLe.Contains(trangThai, StringComparer.Ordinal))
        {
            throw new ArgumentException("Trạng thái bàn không hợp lệ.");
        }
    }

    private static SqlConnection CreateConnection(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string không được để trống.", nameof(connectionString));
        }

        return new SqlConnection(connectionString);
    }

    private static BanAn ReadBanAn(SqlDataReader reader) =>
        new(reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3));

    private static void AddTableParameters(SqlCommand command, BanAn table)
    {
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = table.MaBan;
        command.Parameters.Add("@KhuVuc", SqlDbType.NVarChar, 50).Value = table.KhuVuc;
        command.Parameters.Add("@SucChua", SqlDbType.Int).Value = table.SucChua;
        command.Parameters.Add("@TrangThaiBan", SqlDbType.NVarChar, 30).Value = table.TrangThaiBan;
    }
}
