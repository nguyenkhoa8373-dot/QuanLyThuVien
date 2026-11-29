using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.UI.Views
{
    public partial class PhieuMuonView : UserControl
    {
        private readonly PhieuMuonBLL _phieuMuonBLL = new();
        private readonly DocGiaBLL _docGiaBLL = new();
        private readonly SachBLL _sachBLL = new();

        private readonly ObservableCollection<ChiTietPhieuMuonDTO> _gioSach = new();

        public PhieuMuonView()
        {
            InitializeComponent();
            dgGioSach.ItemsSource = _gioSach;
            dpHanTra.SelectedDate = DateTime.Today.AddDays(7);
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                dgPhieuMuon.ItemsSource = _phieuMuonBLL.LayDanhSachPhieuMuon();
                cboDocGia.ItemsSource = _docGiaBLL.LayDanhSachDocGia();
                cboSach.ItemsSource = _sachBLL.LayDanhSachSach();
                dgChiTiet.ItemsSource = null;
                lblChiTietHeader.Text = "Chi tiết sách trong phiếu";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgPhieuMuon_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgPhieuMuon.SelectedItem is PhieuMuonDTO pm)
            {
                txtMaPhieu.Text = pm.MaPhieu;
                cboDocGia.SelectedValue = pm.MaDocGia;
                dpHanTra.SelectedDate = pm.HanTra;

                dgChiTiet.ItemsSource = _phieuMuonBLL.LayChiTietCuaPhieu(pm.MaPhieu);
                lblChiTietHeader.Text = $"Chi tiết sách trong phiếu {pm.MaPhieu}";
            }
        }

        private void BtnThemSachVaoGio_Click(object sender, RoutedEventArgs e)
        {
            if (cboSach.SelectedItem is not SachDTO sach)
            {
                MessageBox.Show("Vui lòng chọn sách.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int sl) || sl <= 0)
            {
                MessageBox.Show("Số lượng mượn phải lớn hơn 0.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var daCo = _gioSach.FirstOrDefault(x => x.MaSach.Equals(sach.MaSach, StringComparison.OrdinalIgnoreCase));
            if (daCo != null)
            {
                daCo.SoLuongMuon += sl;
                dgGioSach.Items.Refresh();
            }
            else
            {
                _gioSach.Add(new ChiTietPhieuMuonDTO
                {
                    MaSach = sach.MaSach,
                    TenSach = sach.TenSach,
                    SoLuongMuon = sl
                });
            }
        }

        private void BtnXoaKhoiGio_Click(object sender, RoutedEventArgs e)
        {
            if (dgGioSach.SelectedItem is ChiTietPhieuMuonDTO item)
            {
                _gioSach.Remove(item);
            }
        }

        private void BtnTaoPhieu_Click(object sender, RoutedEventArgs e)
        {
            var phieu = new PhieuMuonDTO
            {
                MaPhieu = txtMaPhieu.Text.Trim(),
                MaDocGia = cboDocGia.SelectedValue?.ToString(),
                NgayMuon = DateTime.Now,
                HanTra = dpHanTra.SelectedDate
            };

            if (_phieuMuonBLL.TaoPhieuMuon(phieu, _gioSach.ToList(), out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                LamMoiForm();
                TaiDuLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Không thể tạo phiếu", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSuaPhieu_Click(object sender, RoutedEventArgs e)
        {
            var phieu = new PhieuMuonDTO
            {
                MaPhieu = txtMaPhieu.Text.Trim(),
                MaDocGia = cboDocGia.SelectedValue?.ToString(),
                HanTra = dpHanTra.SelectedDate
            };

            if (_phieuMuonBLL.SuaPhieuMuon(phieu, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                TaiDuLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Không thể sửa", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnTraSach_Click(object sender, RoutedEventArgs e)
        {
            string maPhieu = txtMaPhieu.Text.Trim();
            if (string.IsNullOrEmpty(maPhieu))
            {
                MessageBox.Show("Vui lòng chọn phiếu cần trả sách.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_phieuMuonBLL.TraSach(maPhieu, out string thongBao))
            {
                MessageBox.Show(thongBao, "Trả sách", MessageBoxButton.OK, MessageBoxImage.Information);
                TaiDuLieu();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnXoaPhieu_Click(object sender, RoutedEventArgs e)
        {
            string maPhieu = txtMaPhieu.Text.Trim();
            if (string.IsNullOrEmpty(maPhieu))
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa phiếu {maPhieu}?", "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (_phieuMuonBLL.XoaPhieuMuon(maPhieu, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    LamMoiForm();
                    TaiDuLieu();
                }
                else
                {
                    MessageBox.Show(thongBao, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void LamMoiForm()
        {
            txtMaPhieu.Clear();
            cboDocGia.SelectedIndex = -1;
            dpHanTra.SelectedDate = DateTime.Today.AddDays(7);
            _gioSach.Clear();
            txtSoLuong.Text = "1";
        }

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            LamMoiForm();
            TaiDuLieu();
        }
    }
}