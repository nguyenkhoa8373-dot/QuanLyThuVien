using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;
using QuanLyThuVien.UI.Controls;

namespace QuanLyThuVien.UI.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly SachBLL _sachBLL = new();
        private readonly DocGiaBLL _docGiaBLL = new();
        private readonly PhieuMuonBLL _phieuMuonBLL = new();
        private readonly ThongKeBLL _thongKeBLL = new();

        private string? _selectedMaPhieu;
        public Action? OnMoPhieuMuon { get; set; }

        private class PhieuMoRow
        {
            public string MaPhieu { get; set; } = string.Empty;
            public string TenDocGia { get; set; } = string.Empty;
            public DateTime? NgayMuon { get; set; }
            public DateTime? HanTra { get; set; }
            public string TinhTrang { get; set; } = string.Empty;
            public decimal PhatTamTinh { get; set; }
            public string PhatTamTinhText => PhatTamTinh > 0 ? $"{PhatTamTinh:N0}đ" : "0đ";
        }

        public DashboardView()
        {
            InitializeComponent();
            Loaded += (_, _) => TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                var dsSach = _sachBLL.LayDanhSachSach();
                var dsDocGia = _docGiaBLL.LayDanhSachDocGia();
                var dsPhieu = _phieuMuonBLL.LayDanhSachPhieuMuon();

                // Lấy toàn bộ chi tiết 1 lần để tính toán biểu đồ & KPI
                var tatCaChiTiet = new List<(PhieuMuonDTO Phieu, ChiTietPhieuMuonDTO CT)>();
                foreach (var p in dsPhieu)
                {
                    foreach (var ct in _phieuMuonBLL.LayChiTietCuaPhieu(p.MaPhieu))
                    {
                        tatCaChiTiet.Add((p, ct));
                    }
                }

                // 1. Cập nhật 4 thẻ KPI
                int tongDangMuon = tatCaChiTiet
                    .Where(x => string.Equals(x.CT.TrangThai, "Đang mượn", StringComparison.OrdinalIgnoreCase))
                    .Sum(x => x.CT.SoLuongMuon);

                int soDocGiaDangMuon = tatCaChiTiet
                    .Where(x => string.Equals(x.CT.TrangThai, "Đang mượn", StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.Phieu.MaDocGia)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();

                lblDangMuon.Text = tongDangMuon.ToString("N0");
                lblDocGiaDangMuon.Text = $"{soDocGiaDangMuon} độc giả đang mượn";

                _thongKeBLL.LayDanhSachDocGiaQuaHan(out var dsQuaHan, out _);
                lblQuaHan.Text = dsQuaHan.Count.ToString("N0");
                lblPhatDuKien.Text = $"Phạt dự kiến: {dsQuaHan.Sum(x => x.TienPhatDuKien):N0}đ";

                lblTonKho.Text = dsSach.Sum(s => s.SoLuongTon ?? 0).ToString("N0");
                lblTongDauSach.Text = $"{dsSach.Count} đầu sách";

                _thongKeBLL.TinhTongTienPhatThangNay(out decimal doanhThuPhatThang, out _);
                lblDoanhThuPhat.Text = $"{doanhThuPhatThang:N0}đ";
                lblTongDocGia.Text = $"Tổng: {dsDocGia.Count} độc giả";

                // 2. Bảng Phiếu đang mở & quá hạn
                var phieuMoRows = new List<PhieuMoRow>();
                var mapPhatQuaHan = dsQuaHan.ToDictionary(q => q.MaPhieu, q => q.TienPhatDuKien, StringComparer.OrdinalIgnoreCase);

                foreach (var p in dsPhieu)
                {
                    string trangThai = _phieuMuonBLL.LayTrangThaiPhieu(p);
                    if (trangThai != "Đã trả")
                    {
                        phieuMoRows.Add(new PhieuMoRow
                        {
                            MaPhieu = p.MaPhieu,
                            TenDocGia = string.IsNullOrWhiteSpace(p.TenDocGia) ? (p.MaDocGia ?? "") : p.TenDocGia,
                            NgayMuon = p.NgayMuon,
                            HanTra = p.HanTra,
                            TinhTrang = trangThai,
                            PhatTamTinh = mapPhatQuaHan.TryGetValue(p.MaPhieu, out decimal phat) ? phat : 0
                        });
                    }
                }
                dgPhieuDangMo.ItemsSource = phieuMoRows.OrderBy(r => r.HanTra).ToList();

                // 3. Top sách mượn nhiều
                _thongKeBLL.LayTopSachMuonNhieuNhat(5, out var topSach, out _);
                lstTopSach.ItemsSource = topSach;

                // 4. Vẽ 2 Biểu đồ đường cong mượt
                VeBieuDoMuonVaDoanhThu(tatCaChiTiet);
                VeBieuDoTonKhoTheLoai(dsSach, tatCaChiTiet);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu tổng quan: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void VeBieuDoMuonVaDoanhThu(List<(PhieuMuonDTO Phieu, ChiTietPhieuMuonDTO CT)> tatCaChiTiet)
        {
            var labels = new List<string>();
            var luongMuon = new List<double>();
            var doanhThuNghinVnd = new List<double>();

            bool theoThang = cboKyThongKe.SelectedIndex == 1;

            if (!theoThang)
            {
                // 7 ngày gần nhất
                for (int i = 6; i >= 0; i--)
                {
                    DateTime ngay = DateTime.Today.AddDays(-i);
                    labels.Add(ngay.ToString("dd/MM"));

                    int soCuon = tatCaChiTiet
                        .Where(x => x.Phieu.NgayMuon.HasValue && x.Phieu.NgayMuon.Value.Date == ngay)
                        .Sum(x => x.CT.SoLuongMuon);

                    decimal tienPhat = tatCaChiTiet
                        .Where(x => x.CT.NgayTra.HasValue && x.CT.NgayTra.Value.Date == ngay)
                        .Sum(x => x.CT.TienPhat ?? 0m);

                    luongMuon.Add(soCuon);
                    doanhThuNghinVnd.Add((double)(tienPhat / 1000m));
                }
            }
            else
            {
                // 6 tháng gần nhất
                for (int i = 5; i >= 0; i--)
                {
                    DateTime thang = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-i);
                    labels.Add($"T{thang.Month}/{thang.Year % 100}");

                    int soCuon = tatCaChiTiet
                        .Where(x => x.Phieu.NgayMuon.HasValue &&
                                    x.Phieu.NgayMuon.Value.Year == thang.Year &&
                                    x.Phieu.NgayMuon.Value.Month == thang.Month)
                        .Sum(x => x.CT.SoLuongMuon);

                    decimal tienPhat = tatCaChiTiet
                        .Where(x => x.CT.NgayTra.HasValue &&
                                    x.CT.NgayTra.Value.Year == thang.Year &&
                                    x.CT.NgayTra.Value.Month == thang.Month)
                        .Sum(x => x.CT.TienPhat ?? 0m);

                    luongMuon.Add(soCuon);
                    doanhThuNghinVnd.Add((double)(tienPhat / 1000m));
                }
            }

            chartMuonDoanhThu.SetData(labels, new List<ChartSeries>
            {
                new ChartSeries
                {
                    Name = "Lượng mượn (cuốn)",
                    Values = luongMuon,
                    StrokeColor = Color.FromRgb(16, 185, 129),
                    Unit = "cuốn"
                },
                new ChartSeries
                {
                    Name = "Doanh thu phạt (nghìn đ)",
                    Values = doanhThuNghinVnd,
                    StrokeColor = Color.FromRgb(59, 56, 245),
                    Unit = "nghìn đ"
                }
            });
        }

        private void VeBieuDoTonKhoTheLoai(List<SachDTO> dsSach, List<(PhieuMuonDTO Phieu, ChiTietPhieuMuonDTO CT)> tatCaChiTiet)
        {
            var nhomTheLoai = dsSach
                .GroupBy(s => string.IsNullOrWhiteSpace(s.TheLoai) ? "Khác" : s.TheLoai.Trim())
                .Take(6)
                .ToList();

            var labels = new List<string>();
            var tonKhoValues = new List<double>();
            var dangMuonValues = new List<double>();

            foreach (var group in nhomTheLoai)
            {
                string tenRutGon = group.Key.Length > 9 ? group.Key[..9] + "…" : group.Key;
                labels.Add(tenRutGon);

                tonKhoValues.Add(group.Sum(s => s.SoLuongTon ?? 0));

                var maSachTrongNhom = group.Select(s => s.MaSach).ToHashSet(StringComparer.OrdinalIgnoreCase);
                int dangMuon = tatCaChiTiet
                    .Where(x => string.Equals(x.CT.TrangThai, "Đang mượn", StringComparison.OrdinalIgnoreCase) &&
                                maSachTrongNhom.Contains(x.CT.MaSach))
                    .Sum(x => x.CT.SoLuongMuon);
                dangMuonValues.Add(dangMuon);
            }

            chartTonKhoTheLoai.SetData(labels, new List<ChartSeries>
            {
                new ChartSeries
                {
                    Name = "Tồn kho",
                    Values = tonKhoValues,
                    StrokeColor = Color.FromRgb(124, 58, 237),
                    Unit = "cuốn"
                },
                new ChartSeries
                {
                    Name = "Đang mượn",
                    Values = dangMuonValues,
                    StrokeColor = Color.FromRgb(225, 29, 72),
                    Unit = "cuốn"
                }
            });
        }

        private void DgPhieuDangMo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPhieuDangMo.SelectedItem is PhieuMoRow row)
            {
                _selectedMaPhieu = row.MaPhieu;
                lblQuickTitle.Text = row.TenDocGia;
                lblQuickSub.Text = $"Phiếu {row.MaPhieu} • {row.TinhTrang}";
                lblQuickAvatar.Text = row.TenDocGia.Length > 0 ? row.TenDocGia[0].ToString().ToUpper() : "ĐG";

                var chiTiet = _phieuMuonBLL.LayChiTietCuaPhieu(row.MaPhieu);
                lstQuickBooks.ItemsSource = chiTiet;
                lblQuickCount.Text = chiTiet.Sum(c => c.SoLuongMuon).ToString();
                btnTraNhanh.Visibility = Visibility.Visible;
            }
        }

        private void BtnTraNhanh_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaPhieu)) return;

            if (MessageBox.Show($"Xác nhận trả toàn bộ sách của phiếu {_selectedMaPhieu}?", "Trả sách", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                if (_phieuMuonBLL.TraSach(_selectedMaPhieu, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    _selectedMaPhieu = null;
                    btnTraNhanh.Visibility = Visibility.Collapsed;
                    lstQuickBooks.ItemsSource = null;
                    lblQuickTitle.Text = "Chưa chọn phiếu";
                    lblQuickSub.Text = "Bấm vào 1 phiếu để xem";
                    lblQuickCount.Text = "0";
                    TaiDuLieu();
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void CboKyThongKe_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) TaiDuLieu();
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e) => TaiDuLieu();

        private void BtnXemTatCa_Click(object sender, RoutedEventArgs e) => OnMoPhieuMuon?.Invoke();
    }
}