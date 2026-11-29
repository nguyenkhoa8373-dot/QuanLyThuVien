using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyThuVien.DAL
{
    public class ThongKeDAL
    {
        public DataTable LayDanhSachDocGiaQuaHan(decimal tienPhatMoiNgay = 5000m)
        {
            DataTable dt = new DataTable();
            const string sql = @"
                SELECT pm.MaPhieu, pm.MaDocGia, dg.TenDocGia, pm.HanTra,
                       DATEDIFF(day, CAST(pm.HanTra AS DATE), CAST(GETDATE() AS DATE)) AS SoNgayTre,
                       (DATEDIFF(day, CAST(pm.HanTra AS DATE), CAST(GETDATE() AS DATE)) * @TienPhatMoiNgay) AS TienPhatDuKien
                FROM PhieuMuon pm
                INNER JOIN DocGia dg ON dg.MaDocGia = pm.MaDocGia
                INNER JOIN ChiTietPhieuMuon ct ON ct.MaPhieu = pm.MaPhieu
                WHERE ct.TrangThai = N'Đang mượn'
                  AND pm.HanTra IS NOT NULL
                  AND CAST(pm.HanTra AS DATE) < CAST(GETDATE() AS DATE)
                  AND dg.IsDeleted = 0
                ORDER BY pm.HanTra";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@TienPhatMoiNgay", SqlDbType.Decimal).Value = tienPhatMoiNgay;
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public DataTable LayTopSachMuonNhieuNhat(int soLuongTop)
        {
            DataTable dt = new DataTable();
            const string sql = @"
                SELECT TOP (@Top) s.MaSach, s.TenSach, s.TheLoai, SUM(ct.SoLuongMuon) AS TongLuotMuon
                FROM Sach s
                INNER JOIN ChiTietPhieuMuon ct ON s.MaSach = ct.MaSach
                WHERE s.IsDeleted = 0
                GROUP BY s.MaSach, s.TenSach, s.TheLoai
                ORDER BY TongLuotMuon DESC";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Top", SqlDbType.Int).Value = soLuongTop;
                conn.Open();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public decimal TinhTongTienPhatThangNay()
        {
            const string sql = @"
                SELECT ISNULL(SUM(TienPhat), 0)
                FROM ChiTietPhieuMuon
                WHERE TrangThai = N'Đã trả'
                  AND MONTH(NgayTra) = MONTH(GETDATE())
                  AND YEAR(NgayTra) = YEAR(GETDATE())";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }

        public Dictionary<string, int> DemSachDangMuonTheoDocGia()
        {
            var result = new Dictionary<string, int>();
            const string sql = @"
                SELECT dg.MaDocGia, SUM(ct.SoLuongMuon) AS TongSach
                FROM DocGia dg
                LEFT JOIN PhieuMuon pm ON pm.MaDocGia = dg.MaDocGia
                LEFT JOIN ChiTietPhieuMuon ct ON ct.MaPhieu = pm.MaPhieu AND ct.TrangThai = N'Đang mượn'
                WHERE dg.IsDeleted = 0
                GROUP BY dg.MaDocGia";

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        string ma = rd["MaDocGia"] == DBNull.Value ? string.Empty : rd["MaDocGia"].ToString() ?? string.Empty;
                        int tong = rd["TongSach"] == DBNull.Value ? 0 : Convert.ToInt32(rd["TongSach"]);

                        if (!string.IsNullOrEmpty(ma))
                        {
                            result[ma] = tong;
                        }
                    }
                }
            }
            return result;
        }
    }
}