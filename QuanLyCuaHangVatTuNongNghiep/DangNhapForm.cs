using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class DangNhapForm : Form
    {
        public DangNhapForm()
        {
            InitializeComponent();
            // Đảm bảo mật khẩu bị ẩn khi vừa mở form
            txtPassWord.UseSystemPasswordChar = true;
        }

        QuanLyVatTuContext context = new QuanLyVatTuContext();

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text.Trim();
            string password = txtPassWord.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!");
                return;
            }

            try
            {
                // 1. Tìm nhân viên
                var nv = context.NhanViens.FirstOrDefault(x => x.TenDangNhap == username);

                if (nv == null)
                {
                    MessageBox.Show("Sai tài khoản!");
                    return;
                }

                // 2. Kiểm tra mật khẩu bằng BCrypt
                if (!BC.Verify(password, nv.MatKhau))
                {
                    MessageBox.Show("Sai mật khẩu!");
                    return;
                }

                // --- LOGIC: ĐĂNG NHẬP LẦN ĐẦU & XÓA DỮ LIỆU ---
                // Giả sử ta dùng tài khoản 'admin' để thực hiện việc này
                /*if (username.ToLower() == "admin")
                {
                    // Kiểm tra xem đây có phải lần đầu không (ví dụ dựa trên cột ghi chú hoặc một bảng cấu hình)
                    // Ở đây mình ví dụ logic: Nếu chưa có bất kỳ Hóa đơn nào thì coi như là "trạng thái sạch" 
                    // hoặc bạn có thể tạo 1 file .txt/biến để đánh dấu. 

                    // Cách quyết liệt: Hỏi người dùng có muốn Reset toàn bộ hệ thống không
                    DialogResult result = MessageBox.Show("Bạn đang đăng nhập với quyền Admin hệ thống. Bạn có muốn dọn dẹp (Xóa sạch) dữ liệu giao dịch cũ để bắt đầu mới không?",
                                                          "Xác nhận Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        //XoaTatCaDuLieuCu();
                        MessageBox.Show("Đã dọn dẹp hệ thống thành công!");
                    }
                }*/

                // 3. Đăng nhập thành công
                AuthHelper.CurrentUser = nv; // Gán user trước khi mở form chính
                MainForm main = new MainForm(nv);
                main.Show();

                // Khi đóng MainForm thì thoát toàn bộ ứng dụng
                main.FormClosed += (s, args) => Application.Exit();

                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối cơ sở dữ liệu: " + ex.Message);
            }
        }

        /*private void XoaTatCaDuLieuCu()
        {
            try
            {
                // Xóa theo thứ tự từ bảng con (chứa khóa ngoại) đến bảng cha để tránh lỗi ràng buộc
                context.HoaDonBans.RemoveRange(context.HoaDonBans);
                context.HoaDonMuas.RemoveRange(context.HoaDonMuas);
                context.KhachHangs.RemoveRange(context.KhachHangs);
                context.NhaCungCaps.RemoveRange(context.NhaCungCaps);
                context.SanPhams.RemoveRange(context.SanPhams);

                // Lưu ý: Không xóa chính mình (bảng NhanViens) hoặc chỉ xóa các nhân viên khác trừ Admin
                var nhânViênKhác = context.NhanViens.Where(x => x.TenDangNhap != "admin");
                context.NhanViens.RemoveRange(nhânViênKhác);

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa dữ liệu: " + ex.Message);
            }
        }*/

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txtPassWord_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap_Click(sender, e);
            }
        }

        private void chkHienMatKhau_CheckedChanged_1(object sender, EventArgs e)
        {
            txtPassWord.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void DangNhapForm_Load(object sender, EventArgs e)
        {
            // LƯU Ý: Chỉ chạy đoạn này khi bạn muốn xóa sạch làm lại từ đầu
            // Sau khi chạy xong 1 lần thì nên xóa đoạn code này đi

            try
            {
                // 1. Xóa tất cả nhân viên cũ (trừ trường hợp muốn giữ lại ai đó)
                var allNV = context.NhanViens.ToList();
                if (allNV.Count > 0)
                {
                    context.NhanViens.RemoveRange(allNV);
                    context.SaveChanges();
                }

                // 2. Thêm lại tài khoản admin "sạch"
                NhanVien admin = new NhanVien
                {
                    HoVaTen = "Admin Hệ Thống",
                    TenDangNhap = "admin",
                    // Mã hóa mật khẩu 123
                    DienThoai = "0123456789",
                    DiaChi = "System",
                    MatKhau = BCrypt.Net.BCrypt.HashPassword("123"),
                    QuyenHan = true,
                    LoaiNhanVien = "BanLe"
                };

                context.NhanViens.Add(admin);
                context.SaveChanges();

               // MessageBox.Show("Hệ thống đã xóa dữ liệu cũ và tạo tài khoản admin: admin / 123");
            }
            catch (Exception ex)
            {
                // Có thể lỗi do ràng buộc khóa ngoại nếu nhân viên đã có hóa đơn
                MessageBox.Show("Lỗi khi làm mới dữ liệu: " + ex.Message);
            }
        }
    }
}