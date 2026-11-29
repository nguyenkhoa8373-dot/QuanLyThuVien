using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class SachDAL
    {
        public List<SachDTO> LayDanhSachSach()
        {
            List<SachDTO> danhSach = new List<SachDTO>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM Sach WHERE IsDeleted = 0";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        danhSach.Add(new SachDTO
                        {
                            MaSach = reader["MaSach"].ToString() ?? string.Empty,
                            TenSach = reader["TenSach"].ToString() ?? string.Empty,
                            TheLoai = reader["TheLoai"] == DBNull.Value ? null : reader["TheLoai"].ToString(),
                            SoLuongTon = reader["SoLuongTon"] == DBNull.Value ? null : Convert.ToInt32(reader["SoLuongTon"]),
                            IsDeleted = reader["IsDeleted"] == DBNull.Value ? null : Convert.ToBoolean(reader["IsDeleted"])
                        });
                    }
                }
            }
            return danhSach;
        }

        public bool ThemSach(SachDTO sach)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "INSERT INTO Sach (MaSach, TenSach, TheLoai, SoLuongTon, IsDeleted) VALUES (@MaSach, @TenSach, @TheLoai, @SoLuongTon, 0)";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);
                    cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
                    cmd.Parameters.AddWithValue("@TheLoai", (object?)sach.TheLoai ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoLuongTon", (object?)sach.SoLuongTon ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool SuaSach(SachDTO sach)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Sach SET TenSach = @TenSach, TheLoai = @TheLoai, SoLuongTon = @SoLuongTon WHERE MaSach = @MaSach AND IsDeleted = 0";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSach", sach.MaSach);
                    cmd.Parameters.AddWithValue("@TenSach", sach.TenSach);
                    cmd.Parameters.AddWithValue("@TheLoai", (object?)sach.TheLoai ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SoLuongTon", (object?)sach.SoLuongTon ?? DBNull.Value);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaSach(string maSach)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE Sach SET IsDeleted = 1 WHERE MaSach = @MaSach";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaSach", maSach);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}