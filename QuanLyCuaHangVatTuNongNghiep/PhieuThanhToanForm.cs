using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class PhieuThanhToanForm : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        int id = 0;

        public PhieuThanhToanForm()
        {
            InitializeComponent();

            StyleIcon(pcbThem);
            StyleIcon(pcbXoa);
            StyleIcon(pcbSua);
            StyleIcon(pcbLuu);
            StyleIcon(pcbThoat);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbHuyBo);
        }

        private void PhieuThanhToanForm_Load(object sender, EventArgs e)
        {
            LoadCombo();
            LoadData();
            ResetForm();
            dgvPhieuThanhToan.BorderStyle = BorderStyle.None;
            dgvPhieuThanhToan.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvPhieuThanhToan.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvPhieuThanhToan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            dgvPhieuThanhToan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPhieuThanhToan.EnableHeadersVisualStyles = false;
        }

        // ================= LOAD COMBO =================
        void LoadCombo()
        {
            try
            {
                // ===== HÓA ĐƠN =====
                cbHoaDon.DataSource = null;
                cbHoaDon.DataSource = context.HoaDonBans.ToList();
                cbHoaDon.ValueMember = "Id";
                cbHoaDon.DisplayMember = "Id";
                cbHoaDon.SelectedIndex = -1;

                // ===== PHƯƠNG THỨC =====
                cbPhuongThuc.DataSource = new string[]
                {
                    "Tiền mặt",
                    "Chuyển khoản"
                };

                // ===== TRẠNG THÁI =====
                cbTrangThai.DataSource = new string[]
                {
                    "Đã thanh toán",
                    "Chưa thanh toán"
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load combo: " + ex.Message);
            }
        }

        // ================= LOAD DATA =================
        void LoadData()
        {
            dgvPhieuThanhToan.AutoGenerateColumns = false;

            var data = context.PhieuThanhToans
                .Include(x => x.HoaDonBan)
                .Select(x => new
                {
                    x.Id,
                    x.HoaDonID,
                    x.NgayThanhToan,
                    x.SoTien,
                    x.PhuongThuc,
                    x.TrangThai
                })
                .ToList();

            dgvPhieuThanhToan.DataSource = data;
        }

        // ================= RESET =================
        void ResetForm()
        {
            id = 0;
            cbHoaDon.SelectedIndex = -1;
            txtSoTien.Text = "";

            if (cbPhuongThuc.Items.Count > 0)
                cbPhuongThuc.SelectedIndex = 0;

            if (cbTrangThai.Items.Count > 0)
                cbTrangThai.SelectedIndex = 0;
        }

        // ================= THÊM =================
        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            ResetForm();
        }

        // ================= SỬA =================
        private void pcbSua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbSua);

            if (dgvPhieuThanhToan.CurrentRow == null)
            {
                MessageBox.Show("Chọn phiếu!");
                return;
            }

            id = Convert.ToInt32(dgvPhieuThanhToan.CurrentRow.Cells["Id"].Value);

            var p = context.PhieuThanhToans.Find(id);

            if (p != null)
            {
                cbHoaDon.SelectedValue = p.HoaDonID;
                txtSoTien.Text = p.SoTien.ToString();
                cbPhuongThuc.Text = p.PhuongThuc;
                cbTrangThai.Text = p.TrangThai;
            }
        }

        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXoa);

            if (dgvPhieuThanhToan.CurrentRow == null)
            {
                MessageBox.Show("Chọn phiếu!");
                return;
            }

            if (MessageBox.Show("Xóa phiếu?", "Xác nhận",
                MessageBoxButtons.YesNo) == DialogResult.No)
                return;

            int id = Convert.ToInt32(dgvPhieuThanhToan.CurrentRow.Cells["Id"].Value);

            var p = context.PhieuThanhToans.Find(id);

            if (p != null)
            {
                context.PhieuThanhToans.Remove(p);
                context.SaveChanges();
            }

            MessageBox.Show("Đã xóa!");
            LoadData();
        }

        // ================= LƯU =================
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);

            if (cbHoaDon.SelectedValue == null)
            {
                MessageBox.Show("Chọn hóa đơn!");
                return;
            }

            if (!decimal.TryParse(txtSoTien.Text, out decimal soTien) || soTien <= 0)
            {
                MessageBox.Show("Số tiền không hợp lệ!");
                return;
            }

            var hd = context.HoaDonBans
                .Include(x => x.HoaDonBan_CTs)
                .FirstOrDefault(x => x.colId == (int)cbHoaDon.SelectedValue);

            if (hd == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
                return;
            }

            decimal tongTien = hd.HoaDonBan_CTs.Sum(x => x.SoLuongBan * x.DonGiaBan);

            if (soTien > tongTien)
            {
                MessageBox.Show("Số tiền vượt quá tổng hóa đơn!");
                return;
            }

            PhieuThanhToan p;

            if (id == 0)
            {
                p = new PhieuThanhToan();
                context.PhieuThanhToans.Add(p);
            }
            else
            {
                p = context.PhieuThanhToans.Find(id);
            }

            p.HoaDonID = (int)cbHoaDon.SelectedValue;
            p.SoTien = soTien;
            p.NgayThanhToan = DateTime.Now;
            p.PhuongThuc = cbPhuongThuc.Text;
            p.TrangThai = cbTrangThai.Text;

            context.SaveChanges();

            MessageBox.Show("Lưu thành công!");
            ResetForm();
            LoadData();
        }

        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            var data = context.PhieuThanhToans
                .Where(x => x.NgayThanhToan >= DateTime.Today.AddDays(-7))
                .Select(x => new
                {
                    x.Id,
                    x.HoaDonID,
                    x.NgayThanhToan,
                    x.SoTien,
                    x.PhuongThuc,
                    x.TrangThai
                })
                .ToList();

            dgvPhieuThanhToan.DataSource = data;

            if (data.Count == 0)
                MessageBox.Show("Không có dữ liệu!");
        }

        // ================= EXPORT =================
        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";

            if (save.ShowDialog() != DialogResult.OK) return;

            using (XLWorkbook wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("PhieuThanhToan");

                ws.Cell(1, 1).Value = "ID";
                ws.Cell(1, 2).Value = "HoaDonID";
                ws.Cell(1, 3).Value = "NgayThanhToan";
                ws.Cell(1, 4).Value = "SoTien";
                ws.Cell(1, 5).Value = "PhuongThuc";
                ws.Cell(1, 6).Value = "TrangThai";

                int row = 2;

                foreach (var x in context.PhieuThanhToans)
                {
                    ws.Cell(row, 1).Value = x.Id;
                    ws.Cell(row, 2).Value = x.HoaDonID;
                    ws.Cell(row, 3).Value = x.NgayThanhToan;
                    ws.Cell(row, 4).Value = x.SoTien;
                    ws.Cell(row, 5).Value = x.PhuongThuc;
                    ws.Cell(row, 6).Value = x.TrangThai;
                    row++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(save.FileName);
            }

            MessageBox.Show("Xuất Excel OK!");
        }

        // ================= IMPORT =================
        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Excel|*.xlsx";

            if (open.ShowDialog() != DialogResult.OK) return;

            using (XLWorkbook wb = new XLWorkbook(open.FileName))
            {
                var sheet = wb.Worksheet(1);

                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    context.PhieuThanhToans.Add(new PhieuThanhToan
                    {
                        HoaDonID = Convert.ToInt32(row.Cell(2).Value),
                        NgayThanhToan = DateTime.Parse(row.Cell(3).Value.ToString()),
                        SoTien = Convert.ToDecimal(row.Cell(4).Value),
                        PhuongThuc = row.Cell(5).Value.ToString(),
                        TrangThai = row.Cell(6).Value.ToString()
                    });
                }

                context.SaveChanges();
            }

            MessageBox.Show("Import thành công!");
            LoadData();
        }

        // ================= HỦY =================
        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            ResetForm();
        }

        // ================= THOÁT =================
        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // ================= UI =================
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;

            pcb.MouseEnter += (s, e) =>
                pcb.BackColor = Color.FromArgb(0, 120, 215);

            pcb.MouseLeave += (s, e) =>
                pcb.BackColor = Color.Transparent;
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox p)
                    p.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        
    }
}