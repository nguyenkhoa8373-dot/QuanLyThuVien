using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL
{
    public class PhieuMuonDAL
    {
        public bool TaoPhieuMuon(PhieuMuonDTO phieuMuon, List<ChiTietPhieuMuonDTO> danhSachChiTiet)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string queryPhieu = @"
                            INSERT INTO PhieuMuon (MaPhieu, MaDocGia, NgayMuon, HanTra, TrangThai)
                            VALUES (@MaPhieu, @MaDocGia, @NgayMuon, @HanTra, @TrangThai)";
                        using (SqlCommand cmdPhieu = new SqlCommand(queryPhieu, conn, transaction))
                        {
                            cmdPhieu.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = phieuMuon.MaPhieu;
                            cmdPhieu.Parameters.Add("@MaDocGia", SqlDbType.VarChar, 10).Value = (object?)phieuMuon.MaDocGia ?? DBNull.Value;
                            cmdPhieu.Parameters.Add("@NgayMuon", SqlDbType.DateTime).Value = (object?)phieuMuon.NgayMuon ?? DBNull.Value;
                            cmdPhieu.Parameters.Add("@HanTra", SqlDbType.DateTime).Value = (object?)phieuMuon.HanTra ?? DBNull.Value;
                            cmdPhieu.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = (object?)phieuMuon.TrangThai ?? "Đang mượn";
                            cmdPhieu.ExecuteNonQuery();
                        }

                        string queryChiTiet = @"
                            INSERT INTO ChiTietPhieuMuon (MaPhieu, MaSach, SoLuongMuon, TrangThai)
                            VALUES (@MaPhieu, @MaSach, @SoLuongMuon, N'Đang mượn')";

                        string queryTruSach = @"
                            UPDATE Sach SET SoLuongTon = ISNULL(SoLuongTon, 0) - @SoLuongMuon
                            WHERE MaSach = @MaSach AND ISNULL(SoLuongTon, 0) >= @SoLuongMuon";

                        foreach (var chiTiet in danhSachChiTiet)
                        {
                            using (SqlCommand cmdChiTiet = new SqlCommand(queryChiTiet, conn, transaction))
                            {
                                cmdChiTiet.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = phieuMuon.MaPhieu;
                                cmdChiTiet.Parameters.Add("@MaSach", SqlDbType.VarChar, 10).Value = chiTiet.MaSach;
                                cmdChiTiet.Parameters.Add("@SoLuongMuon", SqlDbType.Int).Value = chiTiet.SoLuongMuon;
                                cmdChiTiet.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdTruSach = new SqlCommand(queryTruSach, conn, transaction))
                            {
                                cmdTruSach.Parameters.Add("@SoLuongMuon", SqlDbType.Int).Value = chiTiet.SoLuongMuon;
                                cmdTruSach.Parameters.Add("@MaSach", SqlDbType.VarChar, 10).Value = chiTiet.MaSach;

                                if (cmdTruSach.ExecuteNonQuery() == 0)
                                    throw new InvalidOperationException($"Sách mã {chiTiet.MaSach} không đủ số lượng tồn kho!");
                            }
                        }
                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public bool TraSach(string maPhieu, decimal tienPhatMoiNgay = 5000m)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        List<ChiTietPhieuMuonDTO> danhSachChiTiet = new List<ChiTietPhieuMuonDTO>();
                        string queryLayChiTiet = @"
                            SELECT MaSach, SoLuongMuon
                            FROM ChiTietPhieuMuon
                            WHERE MaPhieu = @MaPhieu AND TrangThai = N'Đang mượn'";
                        using (SqlCommand cmdLay = new SqlCommand(queryLayChiTiet, conn, transaction))
                        {
                            cmdLay.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                            using (SqlDataReader reader = cmdLay.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    danhSachChiTiet.Add(new ChiTietPhieuMuonDTO
                                    {
                                        MaSach = reader["MaSach"].ToString() ?? string.Empty,
                                        SoLuongMuon = Convert.ToInt32(reader["SoLuongMuon"])
                                    });
                                }
                            }
                        }

                        if (danhSachChiTiet.Count == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        string queryHoanSach = @"
                            UPDATE Sach 
                            SET SoLuongTon = ISNULL(SoLuongTon, 0) + @SoLuongMuon 
                            WHERE MaSach = @MaSach";

                        string queryCapNhat = @"
                            UPDATE ChiTietPhieuMuon 
                            SET TrangThai = N'Đã trả', 
                                NgayTra = @NgayTra,
                                TienPhat = CASE 
                                               WHEN DATEDIFF(day, CAST((SELECT HanTra FROM PhieuMuon WHERE MaPhieu = @MaPhieu) AS DATE), CAST(@NgayTra AS DATE)) > 0 
                                               THEN DATEDIFF(day, CAST((SELECT HanTra FROM PhieuMuon WHERE MaPhieu = @MaPhieu) AS DATE), CAST(@NgayTra AS DATE)) * @TienPhatMoiNgay
                                               ELSE 0 
                                           END
                            WHERE MaPhieu = @MaPhieu AND MaSach = @MaSach";

                        DateTime ngayTra = DateTime.Now;

                        foreach (var chiTiet in danhSachChiTiet)
                        {
                            using (SqlCommand cmdHoan = new SqlCommand(queryHoanSach, conn, transaction))
                            {
                                cmdHoan.Parameters.Add("@SoLuongMuon", SqlDbType.Int).Value = chiTiet.SoLuongMuon;
                                cmdHoan.Parameters.Add("@MaSach", SqlDbType.VarChar, 10).Value = chiTiet.MaSach;
                                cmdHoan.ExecuteNonQuery();
                            }

                            using (SqlCommand cmdCapNhat = new SqlCommand(queryCapNhat, conn, transaction))
                            {
                                cmdCapNhat.Parameters.Add("@NgayTra", SqlDbType.DateTime).Value = ngayTra;
                                cmdCapNhat.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                                cmdCapNhat.Parameters.Add("@MaSach", SqlDbType.VarChar, 10).Value = chiTiet.MaSach;
                                cmdCapNhat.Parameters.Add("@TienPhatMoiNgay", SqlDbType.Decimal).Value = tienPhatMoiNgay;
                                cmdCapNhat.ExecuteNonQuery();
                            }
                        }

                        string queryDongPhieu = @"
                            UPDATE PhieuMuon SET TrangThai = N'Đã trả'
                            WHERE MaPhieu = @MaPhieu
                              AND NOT EXISTS (
                                  SELECT 1 FROM ChiTietPhieuMuon
                                  WHERE MaPhieu = @MaPhieu AND TrangThai <> N'Đã trả'
                              )";
                        using (SqlCommand cmdDong = new SqlCommand(queryDongPhieu, conn, transaction))
                        {
                            cmdDong.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                            cmdDong.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<PhieuMuonDTO> LayDanhSachPhieuMuon()
        {
            List<PhieuMuonDTO> list = new List<PhieuMuonDTO>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT pm.MaPhieu, pm.MaDocGia, dg.TenDocGia, dg.DiaChi,
                           pm.NgayMuon, pm.HanTra, pm.TrangThai
                    FROM PhieuMuon pm
                    LEFT JOIN DocGia dg ON pm.MaDocGia = dg.MaDocGia";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new PhieuMuonDTO
                        {
                            MaPhieu = reader["MaPhieu"].ToString() ?? string.Empty,
                            MaDocGia = reader["MaDocGia"] == DBNull.Value ? null : reader["MaDocGia"].ToString(),
                            TenDocGia = reader["TenDocGia"] == DBNull.Value ? null : reader["TenDocGia"].ToString(),
                            DiaChi = reader["DiaChi"] == DBNull.Value ? null : reader["DiaChi"].ToString(),
                            NgayMuon = reader["NgayMuon"] == DBNull.Value ? null : Convert.ToDateTime(reader["NgayMuon"]),
                            HanTra = reader["HanTra"] == DBNull.Value ? null : Convert.ToDateTime(reader["HanTra"]),
                            TrangThai = reader["TrangThai"] == DBNull.Value ? null : reader["TrangThai"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public List<ChiTietPhieuMuonDTO> LayChiTietCuaPhieu(string maPhieu)
        {
            List<ChiTietPhieuMuonDTO> list = new List<ChiTietPhieuMuonDTO>();
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT ct.MaPhieu, ct.MaSach, s.TenSach, ct.SoLuongMuon,
                           ct.TrangThai, ct.NgayTra, ct.TienPhat, ct.TinhTrangKhiTra
                    FROM ChiTietPhieuMuon ct
                    JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE ct.MaPhieu = @MaPhieu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ChiTietPhieuMuonDTO
                            {
                                MaPhieu = reader["MaPhieu"].ToString() ?? string.Empty,
                                MaSach = reader["MaSach"].ToString() ?? string.Empty,
                                TenSach = reader["TenSach"] == DBNull.Value ? null : reader["TenSach"].ToString(),
                                SoLuongMuon = Convert.ToInt32(reader["SoLuongMuon"]),
                                TrangThai = reader["TrangThai"].ToString() ?? string.Empty,
                                NgayTra = reader["NgayTra"] == DBNull.Value ? null : Convert.ToDateTime(reader["NgayTra"]),
                                TienPhat = reader["TienPhat"] == DBNull.Value ? null : Convert.ToDecimal(reader["TienPhat"]),
                                TinhTrangKhiTra = reader["TinhTrangKhiTra"] == DBNull.Value ? null : reader["TinhTrangKhiTra"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public int DemSachDangMuonCuaDocGia(string maDocGia)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT ISNULL(SUM(ct.SoLuongMuon), 0)
                    FROM ChiTietPhieuMuon ct
                    JOIN PhieuMuon pm ON ct.MaPhieu = pm.MaPhieu
                    JOIN DocGia    dg ON pm.MaDocGia = dg.MaDocGia
                    WHERE pm.MaDocGia = @MaDocGia
                      AND ct.TrangThai = N'Đang mượn'
                      AND dg.IsDeleted = 0";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MaDocGia", SqlDbType.VarChar, 10).Value = maDocGia;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public int DemSoLuongDangMuonCuaSach(string maSach)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    SELECT ISNULL(SUM(SoLuongMuon), 0)
                    FROM ChiTietPhieuMuon
                    WHERE MaSach = @MaSach AND TrangThai = N'Đang mượn'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MaSach", SqlDbType.VarChar, 10).Value = maSach;
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public bool SuaPhieuMuon(PhieuMuonDTO phieuMuon)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"
                    UPDATE PhieuMuon
                    SET MaDocGia = @MaDocGia, HanTra = @HanTra
                    WHERE MaPhieu = @MaPhieu AND TrangThai <> N'Đã trả'";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = phieuMuon.MaPhieu;
                    cmd.Parameters.Add("@MaDocGia", SqlDbType.VarChar, 10).Value = (object?)phieuMuon.MaDocGia ?? DBNull.Value;
                    cmd.Parameters.Add("@HanTra", SqlDbType.DateTime).Value = (object?)phieuMuon.HanTra ?? DBNull.Value;
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool XoaPhieuMuon(string maPhieu)
        {
            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string queryHoanKho = @"
                            UPDATE s
                            SET s.SoLuongTon = ISNULL(s.SoLuongTon, 0) + ct.SoLuongMuon
                            FROM Sach s
                            INNER JOIN ChiTietPhieuMuon ct ON s.MaSach = ct.MaSach
                            WHERE ct.MaPhieu = @MaPhieu AND ct.TrangThai = N'Đang mượn'";
                        using (SqlCommand cmdHoan = new SqlCommand(queryHoanKho, conn, transaction))
                        {
                            cmdHoan.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                            cmdHoan.ExecuteNonQuery();
                        }

                        string queryXoaCT = "DELETE FROM ChiTietPhieuMuon WHERE MaPhieu = @MaPhieu";
                        using (SqlCommand cmdCT = new SqlCommand(queryXoaCT, conn, transaction))
                        {
                            cmdCT.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                            cmdCT.ExecuteNonQuery();
                        }

                        string queryXoaPM = "DELETE FROM PhieuMuon WHERE MaPhieu = @MaPhieu";
                        int rows;
                        using (SqlCommand cmdPM = new SqlCommand(queryXoaPM, conn, transaction))
                        {
                            cmdPM.Parameters.Add("@MaPhieu", SqlDbType.VarChar, 10).Value = maPhieu;
                            rows = cmdPM.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return rows > 0;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}