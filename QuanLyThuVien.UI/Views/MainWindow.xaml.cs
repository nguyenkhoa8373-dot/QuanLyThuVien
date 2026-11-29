using System.Windows;
using System.Windows.Controls;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.UI.Views
{
    public partial class MainWindow : Window
    {
        private readonly TaiKhoanDTO _taiKhoanHienTai;

        public MainWindow(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            _taiKhoanHienTai = taiKhoan;

            lblHoTen.Text = string.IsNullOrWhiteSpace(taiKhoan.HoTen) ? taiKhoan.TenDangNhap : taiKhoan.HoTen;
            lblQuyen.Text = taiKhoan.Quyen;
            lblAvatar.Text = lblHoTen.Text.Length > 0 ? lblHoTen.Text[0].ToString().ToUpper() : "U";

            MoTongQuan();
        }

        private void DatNutDangChon(Button activeBtn)
        {
            var normal = (Style)Resources["NavButtonStyle"];
            var active = (Style)Resources["NavButtonActiveStyle"];

            btnTongQuan.Style = normal;
            btnPhieuMuon.Style = normal;
            btnSach.Style = normal;
            btnDocGia.Style = normal;

            activeBtn.Style = active;
        }

        private void MoTongQuan()
        {
            DatNutDangChon(btnTongQuan);
            var view = new DashboardView();
            view.OnMoPhieuMuon = () =>
            {
                DatNutDangChon(btnPhieuMuon);
                MainContent.Content = new PhieuMuonView();
            };
            MainContent.Content = view;
        }

        private void BtnTongQuan_Click(object sender, RoutedEventArgs e) => MoTongQuan();

        private void BtnPhieuMuon_Click(object sender, RoutedEventArgs e)
        {
            DatNutDangChon(btnPhieuMuon);
            MainContent.Content = new PhieuMuonView();
        }

        private void BtnSach_Click(object sender, RoutedEventArgs e)
        {
            DatNutDangChon(btnSach);
            MainContent.Content = new SachView();
        }

        private void BtnDocGia_Click(object sender, RoutedEventArgs e)
        {
            DatNutDangChon(btnDocGia);
            MainContent.Content = new DocGiaView();
        }

        private void BtnDangXuat_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            Application.Current.MainWindow = login;
            login.Show();
            Close();
        }
    }
}