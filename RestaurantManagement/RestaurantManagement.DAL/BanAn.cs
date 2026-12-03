using System.Data;
using Microsoft.Data.SqlClient;

namespace RestaurantManagement.DAL;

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

    public static async Task<List<BanAn>> XemDanhSach()
    {
        const string query = """
            SELECT MaBan, KhuVuc, SucChua, TrangThaiBan
            FROM dbo.BanAn
            ORDER BY KhuVuc, MaBan;
            """;

        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        await using var reader = await command.ExecuteReaderAsync();

        var tables = new List<BanAn>();
        while (await reader.ReadAsync())
        {
            tables.Add(new BanAn(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetString(3)));
        }

        return tables;
    }

    public static async Task<BanAn?> XemThongTinBan(string maBan)
    {
        const string query = """
            SELECT MaBan, KhuVuc, SucChua, TrangThaiBan
            FROM dbo.BanAn
            WHERE MaBan = @MaBan;
            """;

        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan.Trim();
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow);

        return await reader.ReadAsync()
            ? new BanAn(reader.GetString(0), reader.GetString(1), reader.GetInt32(2), reader.GetString(3))
            : null;
    }

    public static async Task<bool> ThemBan(BanAn banAn)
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

        if (!TrangThaiHopLe.Contains(trangThai, StringComparer.Ordinal))
        {
            throw new ArgumentException("Trạng thái bàn không hợp lệ.");
        }

        if (await XemThongTinBan(maBan) is not null)
        {
            throw new ArgumentException($"Mã bàn '{maBan}' đã tồn tại.");
        }

        const string query = """
            INSERT INTO dbo.BanAn (MaBan, KhuVuc, SucChua, TrangThaiBan)
            VALUES (@MaBan, @KhuVuc, @SucChua, @TrangThaiBan);
            """;

        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan;
        command.Parameters.Add("@KhuVuc", SqlDbType.NVarChar, 50).Value = khuVuc;
        command.Parameters.Add("@SucChua", SqlDbType.Int).Value = banAn.SucChua;
        command.Parameters.Add("@TrangThaiBan", SqlDbType.NVarChar, 30).Value = trangThai;

        return await command.ExecuteNonQueryAsync() == 1;
    }

    public static async Task<bool> SuaThongTinBan(string maBanGoc, BanAn banAn)
    {
        var maBan = banAn.MaBan.Trim();
        var khuVuc = banAn.KhuVuc.Trim();
        var trangThai = banAn.TrangThaiBan.Trim();
        maBanGoc = maBanGoc.Trim();

        if (maBan.Length == 0 || maBan.Length > 20)
        {
            throw new ArgumentException("Mã bàn phải có từ 1 đến 20 ký tự.");
        }

        if (maBan != maBanGoc && await XemThongTinBan(maBan) is not null)
        {
            throw new ArgumentException($"Mã bàn '{maBan}' đã tồn tại.");
        }

        if (khuVuc.Length == 0 || khuVuc.Length > 50)
        {
            throw new ArgumentException("Khu vực phải có từ 1 đến 50 ký tự.");
        }

        if (banAn.SucChua <= 0)
        {
            throw new ArgumentException("Sức chứa phải lớn hơn 0.");
        }

        if (!TrangThaiHopLe.Contains(trangThai, StringComparer.Ordinal))
        {
            throw new ArgumentException("Trạng thái bàn không hợp lệ.");
        }

        const string query = """
            UPDATE dbo.BanAn
            SET MaBan = @MaBan,
                KhuVuc = @KhuVuc,
                SucChua = @SucChua,
                TrangThaiBan = @TrangThaiBan
            WHERE MaBan = @MaBanGoc;
            """;

        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan;
        command.Parameters.Add("@MaBanGoc", SqlDbType.NVarChar, 20).Value = maBanGoc;
        command.Parameters.Add("@KhuVuc", SqlDbType.NVarChar, 50).Value = khuVuc;
        command.Parameters.Add("@SucChua", SqlDbType.Int).Value = banAn.SucChua;
        command.Parameters.Add("@TrangThaiBan", SqlDbType.NVarChar, 30).Value = trangThai;

        return await command.ExecuteNonQueryAsync() == 1;
    }

    public static async Task<bool> XoaBan(string maBan)
    {
        maBan = maBan.Trim();

        const string query = """
            DELETE FROM dbo.BanAn
            WHERE MaBan = @MaBan AND TrangThaiBan = @FreeStatus;
            """;

        await using (var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString()))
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

        var banAnHienTai = await XemThongTinBan(maBan);
        if (banAnHienTai is not null && banAnHienTai.TrangThaiBan != TrangThaiHopLe[0])
        {
            throw new InvalidOperationException(
                "Chỉ xóa được bàn đang ở trạng thái Trống. Hãy kiểm tra trạng thái hoặc dữ liệu đang liên kết.");
        }

        return false;
    }

    public static async Task<List<BanAn>> TimKiemBan(
        string? maBan,
        string? khuVuc,
        string? trangThai)
    {
        const string query = """
            SELECT MaBan, KhuVuc, SucChua, TrangThaiBan
            FROM dbo.BanAn
            WHERE (@Code = '' OR MaBan LIKE @CodePattern)
              AND (@Area = '' OR KhuVuc LIKE @AreaPattern)
              AND (@Status = '' OR TrangThaiBan = @Status)
            ORDER BY KhuVuc, MaBan;
            """;

        var trimmedCode = maBan?.Trim() ?? string.Empty;
        var trimmedArea = khuVuc?.Trim() ?? string.Empty;
        var trimmedStatus = trangThai?.Trim() ?? string.Empty;
        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Code", SqlDbType.NVarChar, 20).Value = trimmedCode;
        command.Parameters.Add("@CodePattern", SqlDbType.NVarChar, 22).Value = $"%{trimmedCode}%";
        command.Parameters.Add("@Area", SqlDbType.NVarChar, 50).Value = trimmedArea;
        command.Parameters.Add("@AreaPattern", SqlDbType.NVarChar, 52).Value = $"%{trimmedArea}%";
        command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value = trimmedStatus;
        await using var reader = await command.ExecuteReaderAsync();

        var tables = new List<BanAn>();
        while (await reader.ReadAsync())
        {
            tables.Add(new BanAn(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetString(3)));
        }

        return tables;
    }

    public static async Task<bool> CapNhatTrangThaiBan(string maBan, string trangThai)
    {
        trangThai = trangThai.Trim();
        if (!TrangThaiHopLe.Contains(trangThai, StringComparer.Ordinal))
        {
            throw new ArgumentException("Trạng thái bàn không hợp lệ.");
        }

        const string query = """
            UPDATE dbo.BanAn
            SET TrangThaiBan = @TrangThaiBan
            WHERE MaBan = @MaBan;
            """;

        await using var connection = new SqlConnection(DatabaseConfiguration.GetRequiredConnectionString());
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@MaBan", SqlDbType.NVarChar, 20).Value = maBan.Trim();
        command.Parameters.Add("@TrangThaiBan", SqlDbType.NVarChar, 30).Value = trangThai;

        return await command.ExecuteNonQueryAsync() == 1;
    }
}
