using System.Windows;
using System.Windows.Controls;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.UI.Views
{
    public partial class SachView : UserControl
    {
        private readonly SachBLL _sachBLL = new();

        public SachView()
        {
            InitializeComponent();
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            dgSach.ItemsSource = _sachBLL.TimSach(txtTimKiem.Text);
        }

        private void DgSach_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgSach.SelectedItem is SachDTO s)
            {
                txtMaSach.Text = s.MaSach;
                txtTenSach.Text = s.TenSach;
                txtTheLoai.Text = s.TheLoai ?? string.Empty;
                txtSoLuongTon.Text = (s.SoLuongTon ?? 0).ToString();
            }
        }

        private SachDTO? LayDuLieuForm()
        {
            if (!int.TryParse(txtSoLuongTon.Text.Trim(), out int tonKho))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên hợp lệ.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return null;
            }

            return new SachDTO
            {
                MaSach = txtMaSach.Text,
                TenSach = txtTenSach.Text,
                TheLoai = txtTheLoai.Text,
                SoLuongTon = tonKho
            };
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            var sach = LayDuLieuForm();
            if (sach == null) return;

            if (_sachBLL.ThemSach(sach, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                XoaTrangForm();
                TaiDanhSach();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSua_Click(object sender, RoutedEventArgs e)
        {
            var sach = LayDuLieuForm();
            if (sach == null) return;

            if (_sachBLL.SuaSach(sach, out string thongBao))
            {
                MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                TaiDanhSach();
            }
            else
            {
                MessageBox.Show(thongBao, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnXoa_Click(object sender, RoutedEventArgs e)
        {
            string maSach = txtMaSach.Text.Trim();
            if (string.IsNullOrEmpty(maSach))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa sách mã {maSach}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (_sachBLL.XoaSach(maSach, out string thongBao))
                {
                    MessageBox.Show(thongBao, "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    XoaTrangForm();
                    TaiDanhSach();
                }
                else
                {
                    MessageBox.Show(thongBao, "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void TxtTimKiem_TextChanged(object sender, TextChangedEventArgs e) => TaiDanhSach();

        private void BtnLamMoi_Click(object sender, RoutedEventArgs e)
        {
            txtTimKiem.Clear();
            XoaTrangForm();
            TaiDanhSach();
        }

        private void XoaTrangForm()
        {
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTheLoai.Clear();
            txtSoLuongTon.Clear();
        }
    }
}