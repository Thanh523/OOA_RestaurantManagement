using System.Data;
using Microsoft.Data.SqlClient;
using RestaurantManagement.DTO;

namespace RestaurantManagement.DAL;

public sealed class ManagerRepository
{
    private readonly string _connectionString;

    public ManagerRepository(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string không được để trống.", nameof(connectionString));
        }

        _connectionString = connectionString;
    }

    public async Task<ManagerCredential?> GetActiveByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        const string query = """
            SELECT nv.MaNhanVien, tk.TenDangNhap, nv.TenNhanVien, tk.VaiTro, tk.MatKhauHash
            FROM dbo.TaiKhoan AS tk
            INNER JOIN dbo.NhanVien AS nv ON nv.MaTaiKhoan = tk.MaTaiKhoan
            WHERE tk.TenDangNhap = @Username
              AND tk.VaiTro = @Role
              AND nv.TrangThaiLamViec = @WorkStatus;
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new SqlCommand(query, connection);
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        command.Parameters.Add("@Role", SqlDbType.NVarChar, 30).Value = "Quản lý";
        command.Parameters.Add("@WorkStatus", SqlDbType.NVarChar, 30).Value = "Đang làm";

        await using var reader = await command.ExecuteReaderAsync(
            CommandBehavior.SingleRow,
            cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
        {
            return null;
        }

        return new ManagerCredential(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4));
    }

    public async Task<bool> CreateInitialManagerAsync(
        string username,
        string fullName,
        string passwordHash,
        CancellationToken cancellationToken = default)
    {
        const string countQuery = """
            SELECT COUNT_BIG(1)
            FROM dbo.TaiKhoan WITH (UPDLOCK, HOLDLOCK)
            WHERE VaiTro = N'Quản lý';
            """;
        const string insertAccountQuery = """
            INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhauHash, VaiTro)
            VALUES (@MaTaiKhoan, @Username, @PasswordHash, N'Quản lý');
            """;
        const string insertEmployeeQuery = """
            INSERT INTO dbo.NhanVien
                (TenNhanVien, ChucVu, NgayVaoLam, TrangThaiLamViec, MaTaiKhoan)
            VALUES
                (@FullName, N'Quản lý', CONVERT(date, GETDATE()), N'Đang làm', @MaTaiKhoan);
            """;

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync(cancellationToken);
        using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);

        await using (var countCommand = new SqlCommand(countQuery, connection, transaction))
        {
            var managerCount = Convert.ToInt64(
                await countCommand.ExecuteScalarAsync(cancellationToken));

            if (managerCount > 0)
            {
                transaction.Rollback();
                return false;
            }
        }

        var accountId = $"TK{Guid.NewGuid():N}"[..20];
        await using (var accountCommand = new SqlCommand(insertAccountQuery, connection, transaction))
        {
            accountCommand.Parameters.Add("@MaTaiKhoan", SqlDbType.NVarChar, 20).Value = accountId;
            accountCommand.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
            accountCommand.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = passwordHash;
            await accountCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        await using (var employeeCommand = new SqlCommand(insertEmployeeQuery, connection, transaction))
        {
            employeeCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
            employeeCommand.Parameters.Add("@MaTaiKhoan", SqlDbType.NVarChar, 20).Value = accountId;
            await employeeCommand.ExecuteNonQueryAsync(cancellationToken);
        }

        transaction.Commit();
        return true;
    }
}
