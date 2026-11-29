using System.Windows;
using System.Windows.Controls;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.UI.Views
{
    public partial class DocGiaView : UserControl
    {
        private readonly DocGiaBLL _docGiaBLL = new();

        public DocGiaView()
        {
            InitializeComponent();
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            dgDocGia.ItemsSource = _docGiaBLL.TimDocGia(txtTimKiem.Text);
        }

        private void DgDocGia_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgDocGia.SelectedItem is DocGiaDTO dg)
            {
                txtMaDocGia.Text = dg.MaDocGia;
                txtTenDocGia.Text = dg.TenDocGia;
                txtSoDienThoai.Text = dg.SoDienThoai ?? string.Empty;
                txtDiaChi.Text = dg.DiaChi ?? string.Empty;
            }
        }

        private DocGiaDTO LayDuLieuForm()
        {
            return new DocGiaDTO
            {
                MaDocGia = txtMaDocGia.Text,
                TenDocGia = txtTenDocGia.Text,
                SoDienThoai = txtSoDienThoai.Text,
                DiaChi = txtDiaChi.Text
            };
        }

        private void BtnThem_Click(object sender, RoutedEventArgs e)
        {
            if (_docGiaBLL.ThemDocGia(LayDuLieuForm(), out string thongBao))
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
            if (_docGiaBLL.SuaDocGia(LayDuLieuForm(), out string thongBao))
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
            string maDocGia = txtMaDocGia.Text.Trim();
            if (string.IsNullOrEmpty(maDocGia))
            {
                MessageBox.Show("Vui lòng chọn độc giả cần xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn chắc chắn muốn xóa độc giả mã {maDocGia}?", "Xác nhận", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                if (_docGiaBLL.XoaDocGia(maDocGia, out string thongBao))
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
            txtMaDocGia.Clear();
            txtTenDocGia.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
        }
    }
}