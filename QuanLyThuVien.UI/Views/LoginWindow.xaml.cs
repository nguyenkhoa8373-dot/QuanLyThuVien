using System.Windows;
using System.Windows.Input;
using QuanLyThuVien.BLL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.UI.Views
{
    public partial class LoginWindow : Window
    {
        private readonly TaiKhoanBLL _taiKhoanBLL = new();

        public LoginWindow()
        {
            InitializeComponent();
            txtTenDangNhap.Focus();
        }

        private void BtnDangNhap_Click(object sender, RoutedEventArgs e)
        {
            ThucHienDangNhap();
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ThucHienDangNhap();
            }
        }

        private void ThucHienDangNhap()
        {
            lblLoi.Text = string.Empty;

            if (_taiKhoanBLL.DangNhap(txtTenDangNhap.Text, txtMatKhau.Password, out TaiKhoanDTO? taiKhoan, out string thongBao) && taiKhoan != null)
            {
                var mainWindow = new MainWindow(taiKhoan);
                Application.Current.MainWindow = mainWindow;
                mainWindow.Show();
                Close();
            }
            else
            {
                lblLoi.Text = thongBao;
            }
        }
    }
}