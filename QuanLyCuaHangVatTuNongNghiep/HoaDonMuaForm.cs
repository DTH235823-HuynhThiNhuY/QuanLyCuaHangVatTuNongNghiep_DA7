using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonMuaForm : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        public HoaDonMuaForm()
        {
            InitializeComponent();

            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbLapHoaDon);
            StyleIcon(pcbInHoaDon);
        }

        private void HoaDonMuaForm_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
        }

        // ================= LOAD =================
        void LoadHoaDon()
        {
            dgvHoaDonMua.AutoGenerateColumns = false;

            var data = context.HoaDonMuas
                .Include(x => x.NhanVien)
                .Include(x => x.NhaCungCap)
                .Select(x => new
                {
                    x.colId,
                    x.NgayLap,
                    TenNV = x.NhanVien != null ? x.NhanVien.HoVaTen : "",
                    TenNCC = x.NhaCungCap != null ? x.NhaCungCap.TenNhaCungCap : "",
                    x.TongTien,
                    x.GhiChu
                })
                .ToList();

            dgvHoaDonMua.DataSource = data;
        }

        // ================= THÊM =================
        private void pcbLapHoaDon_Click(object sender, EventArgs e)
        {
            using (HoaDonMua_CTForm f = new HoaDonMua_CTForm())
            {
                f.ShowDialog();
            }

            LoadHoaDon();
        }

        // ================= SỬA =================
        private void pcbSua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbSua);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            if (dgvHoaDonMua.CurrentRow == null)
            {
                MessageBox.Show("Chọn hóa đơn để sửa!");
                return;
            }

            int id = Convert.ToInt32(dgvHoaDonMua.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Bạn có muốn sửa hóa đơn này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            var hd = context.HoaDonMuas.Find(id);

            if (hd != null)
            {
                hd.GhiChu = "Đã sửa lúc " + DateTime.Now;
                context.SaveChanges();

                MessageBox.Show("Cập nhật thành công!");
            }

            LoadHoaDon();
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXoa);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            if (dgvHoaDonMua.CurrentRow == null)
            {
                MessageBox.Show("Chọn hóa đơn để xóa!");
                return;
            }

            int id = Convert.ToInt32(dgvHoaDonMua.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Bạn chắc chắn muốn xóa?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var hd = context.HoaDonMuas
                .Include(x => x.HoaDonMua_CTs)
                .FirstOrDefault(x => x.colId == id);

            if (hd != null)
            {
                if (hd.HoaDonMua_CTs.Any())
                    context.HoaDonMua_CTs.RemoveRange(hd.HoaDonMua_CTs);

                context.HoaDonMuas.Remove(hd);
                context.SaveChanges();

                MessageBox.Show("Xóa thành công!");
            }

            LoadHoaDon();
        }

        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            DateTime from = DateTime.Today.AddDays(-7);
            DateTime to = DateTime.Today;

            var data = context.HoaDonMuas
                .Include(x => x.NhanVien)
                .Include(x => x.NhaCungCap)
                .Where(x => x.NgayLap >= from && x.NgayLap <= to)
                .Select(x => new
                {
                    x.colId,
                    x.NgayLap,
                    TenNV = x.NhanVien != null ? x.NhanVien.HoVaTen : "",
                    TenNCC = x.NhaCungCap != null ? x.NhaCungCap.TenNhaCungCap : "",
                    x.TongTien,
                    x.GhiChu
                })
                .ToList();

            dgvHoaDonMua.DataSource = data;

            if (data.Count == 0)
                MessageBox.Show("Không có dữ liệu!");
        }

        // ================= XUẤT EXCEL =================
        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            SaveFileDialog save = new SaveFileDialog
            {
                Filter = "Excel|*.xlsx"
            };

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var list = context.HoaDonMuas
                        .Include(x => x.NhanVien)
                        .Include(x => x.NhaCungCap)
                        .ToList();

                    DataTable dt = new DataTable("HoaDonMua");

                    dt.Columns.Add("Id");
                    dt.Columns.Add("NgayLap");
                    dt.Columns.Add("NhanVien");
                    dt.Columns.Add("NhaCungCap");
                    dt.Columns.Add("TongTien");
                    dt.Columns.Add("GhiChu");

                    foreach (var x in list)
                    {
                        dt.Rows.Add(
                            x.colId,
                            x.NgayLap,
                            x.NhanVien?.HoVaTen,
                            x.NhaCungCap?.TenNhaCungCap,
                            x.TongTien,
                            x.GhiChu
                        );
                    }

                    wb.Worksheets.Add(dt);
                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất: " + ex.Message);
            }
        }

        // ================= NHẬP EXCEL =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            OpenFileDialog open = new OpenFileDialog
            {
                Filter = "Excel|*.xlsx"
            };

            if (open.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet(1);

                    foreach (var row in sheet.RowsUsed().Skip(1))
                    {
                        HoaDonMua hd = new HoaDonMua
                        {
                            NgayLap = DateTime.Parse(row.Cell(2).Value.ToString()),
                            TongTien = Convert.ToDecimal(row.Cell(5).Value),
                            GhiChu = row.Cell(6).Value.ToString()
                        };

                        context.HoaDonMuas.Add(hd);
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Import thành công!");
                LoadHoaDon();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi import: " + ex.Message);
            }
        }

        // ================= IN =================
        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbInHoaDon);
            MessageBox.Show("Chức năng in đang phát triển!");
        }

        // ================= THOÁT =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // ================= UI ICON =================
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += Pcb_MouseEnter;
            pcb.MouseLeave += Pcb_MouseLeave;
            pcb.MouseDown += Pcb_MouseDown;
            pcb.MouseUp += Pcb_MouseUp;
        }

        private void Pcb_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
            pcb.Padding = new Padding(3);
        }

        private void Pcb_MouseLeave(object sender, EventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.Transparent;
            pcb.Padding = new Padding(0);
        }

        private void Pcb_MouseDown(object sender, MouseEventArgs e)
        {
            (sender as PictureBox).BackColor = Color.FromArgb(0, 150, 136);
        }

        private void Pcb_MouseUp(object sender, MouseEventArgs e)
        {
            (sender as PictureBox).BackColor = Color.FromArgb(0, 120, 215);
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }
    }
}