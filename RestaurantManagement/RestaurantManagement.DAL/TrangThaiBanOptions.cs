namespace RestaurantManagement.DAL;

public static class TrangThaiBanOptions
{
    public const string Trong = "Trống";
    public const string DaDat = "Đã đặt";
    public const string DangPhucVu = "Đang phục vụ";
    public const string DangDon = "Đang dọn";

    public static IReadOnlyList<string> TatCa { get; } =
        Array.AsReadOnly(new[] { Trong, DaDat, DangPhucVu, DangDon });

    public static bool IsValid(string status) =>
        TatCa.Contains(status, StringComparer.Ordinal);
}
