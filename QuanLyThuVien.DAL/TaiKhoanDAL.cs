using System;
using System.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class TaiKhoanDAL
    {
        // Trả về thông tin Tài khoản nếu đúng, trả về null nếu sai; ném exception nếu lỗi CSDL
        public TaiKhoanDTO? DangNhap(string tenDangNhap, string matKhau)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT TenDangNhap, HoTen, Quyen FROM TaiKhoan WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaiKhoanDTO
                            {
                                TenDangNhap = reader["TenDangNhap"].ToString() ?? string.Empty,
                                HoTen = reader["HoTen"].ToString() ?? string.Empty,
                                Quyen = reader["Quyen"].ToString() ?? string.Empty
                            };
                        }
                    }
                }
            }

            return null;
        }
    }
}