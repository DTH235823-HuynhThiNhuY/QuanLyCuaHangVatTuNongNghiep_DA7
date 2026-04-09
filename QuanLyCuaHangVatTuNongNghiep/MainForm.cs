using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class MainForm : Form
    {
        Panel pnlSidebar;
        Panel pnlHeader;
        Panel pnlMain;

        Form currentForm = null; // FORM ĐANG MỞ


        private NhanVien currentUser;

        public MainForm(NhanVien nv)
        {
            InitializeComponent();
            currentUser = nv;



            this.Load += MainForm_Load;
            this.WindowState = FormWindowState.Maximized;
            this.FormBorderStyle = FormBorderStyle.None;
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
            TaoLayout();
            TaoSidebar();
            TaoHeader();

            PhanQuyen();
        }
        void PhanQuyen()
        {
            if (currentUser.QuyenHan) // quản lý
            {
                btnNhanVien.Enabled = true;
                btnSanPham.Enabled = true;
                btnHoaDon.Enabled = true;
            }
            else // nhân viên
            {
                btnNhanVien.Enabled = false; //  cấm
                btnSanPham.Enabled = true;
                btnHoaDon.Enabled = true;
                btnCongNo.Enabled = true;
                btnThanhToan.Enabled = true;
            }
        }
        // ================== LAYOUT ==================
        void TaoLayout()
        {
            pnlSidebar = new Panel()
            {
                Width = 220,
                Dock = DockStyle.Left,
                BackColor = Color.FromArgb(33, 43, 54)
            };

            pnlHeader = new Panel()
            {
                Height = 60,
                Dock = DockStyle.Top,
                BackColor = Color.White
            };

            pnlMain = new Panel()
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 245, 245)
            };

            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }
        Button btnNhanVien, btnSanPham, btnHoaDon;
        Button btnCongNo, btnThanhToan;
        // ================== SIDEBAR ==================
        void TaoSidebar()
        {
            Label lblLogo = new Label()
            {
                Text = "🌿 NÔNG NGHIỆP",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Bottom,
                Height = 60,
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlSidebar.Controls.Add(lblLogo);
            btnNhanVien = TaoMenu("Nhân viên", () => MoForm(new NhanVienForm(currentUser)));
            btnSanPham = TaoMenu("Sản phẩm", () => MoForm(new SanPhamForm()));
            btnHoaDon = TaoMenu("Hóa đơn bán", () => MoForm(new HoaDonBanForm()));
            btnCongNo = TaoMenu("Công nợ", () => MoForm(new CongNoForm()));
            btnThanhToan = TaoMenu("Phiếu thanh toán", () => MoForm(new PhieuThanhToanForm()));
            // MENU (add từ dưới lên để đúng thứ tự)
            var menus = new List<Button>()
            {
                TaoMenu("Dashboard", () => MoDashboard()),
                btnNhanVien,
                TaoMenu("Khách hàng", () => MoForm(new KhachHangForm())),
                TaoMenu("Nhà cung cấp", () => MoForm(new NhaCungCapForm())),
                btnSanPham,
                TaoMenu("Loại sản phẩm", () => MoForm(new LoaiSanPhamForm())),
                TaoMenu("Kho hàng", () => MoForm(new KhoHangForm())),
                TaoMenu("Lịch sử kho", () => MoForm(new LichSuKhoForm())),
                TaoMenu("Hóa đơn mua", () => MoForm(new HoaDonMuaForm())),
                TaoMenu("CT HĐ mua", () => MoForm(new HoaDonMua_CTForm())),
                btnHoaDon,
                TaoMenu("CT HĐ bán", () => MoForm(new HoaDonBan_CTForm())),
                btnCongNo,
                btnThanhToan,
                TaoMenu("Đăng xuất", () => this.Close())
            };

            menus.Reverse();

            foreach (var m in menus)
            {
                pnlSidebar.Controls.Add(m);
            }
        }

        // ================== HEADER ==================
        void TaoHeader()
        {
            Label lblTitle = new Label()
            {
                Text = "HỆ THỐNG QUẢN LÝ CỬA HÀNG VẬT TƯ NÔNG NGHIỆP",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Button btnClose = new Button()
            {
                Text = "X",
                Dock = DockStyle.Right,
                Width = 50,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.Red
            };
            Label lblUser = new Label()
            {
                Text = "Xin chào: " + currentUser.HoVaTen,
                Dock = DockStyle.Left,
                Width = 250,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10, FontStyle.Italic)
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            pnlHeader.Controls.Add(btnClose);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblUser);
        }

        // ================== MENU BUTTON ==================
        Button TaoMenu(string text, Action click)
        {
            Button btn = new Button()
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(33, 43, 54),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 10)
            };

            btn.FlatAppearance.BorderSize = 0;

            btn.MouseEnter += (s, e) =>
                btn.BackColor = Color.FromArgb(0, 120, 215);

            btn.MouseLeave += (s, e) =>
                btn.BackColor = Color.FromArgb(33, 43, 54);

            btn.Click += (s, e) => click();

            return btn;
        }



        // ================== LOAD FORM ==================
        void MoForm(Form f)
        {
            // 🔥 đóng form cũ
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
            }

            currentForm = f;

            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;

            pnlMain.Controls.Clear();
            pnlMain.Controls.Add(f);

            f.Show();
        }

        // ================== DASHBOARD ==================
        void MoDashboard()
        {
            if (currentForm != null)
            {
                currentForm.Close();
                currentForm.Dispose();
                currentForm = null;
            }

            pnlMain.Controls.Clear();

            FlowLayoutPanel fl = new FlowLayoutPanel()
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20)
            };

            //fl.Controls.Add(TaoCard("Doanh thu", "10,000,000"));
            //fl.Controls.Add(TaoCard("Sản phẩm", "120"));
            //fl.Controls.Add(TaoCard("Nhân viên", "5"));

            pnlMain.Controls.Add(fl);
        }

        Panel TaoCard(string title, string value)
        {
            Panel card = new Panel()
            {
                Width = 200,
                Height = 100,
                BackColor = Color.White,
                Margin = new Padding(10)
            };

            Label lbl1 = new Label()
            {
                Text = title,
                Dock = DockStyle.Top,
                ForeColor = Color.Gray
            };

            Label lbl2 = new Label()
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(lbl2);
            card.Controls.Add(lbl1);

            return card;
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}