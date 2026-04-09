using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonBanForm : Form
    {
        
        public HoaDonBanForm()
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

        QuanLyVatTuContext context = new QuanLyVatTuContext();

        private void HoaDonBanForm_Load(object sender, EventArgs e)
        {
            LoadHoaDon();
        }
       
        // ================= LOAD =================
        void LoadHoaDon()
        {
            dgvHoaDonBan.AutoGenerateColumns = false;

            var hd = context.HoaDonBans
                .Include(x => x.NhanVien)
                .Include(x => x.KhachHang)
                .Include(x => x.HoaDonBan_CTs)
                .Select(r => new DanhSachHoaDonBan
                {
                    colId = r.colId,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien != null ? r.NhanVien.HoVaTen : "",
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang != null ? r.KhachHang.HoVaTen : "",
                    NgayLap = r.NgayLap,
                    GhiChuHoaDon = r.GhiChuHoaDon,

                    TongTienHoaDon = r.HoaDonBan_CTs.Any()
                        ? r.HoaDonBan_CTs.Sum(ct => ct.SoLuongBan * ct.DonGiaBan)
                        : 0,

                    XemChiTiet = "Xem"
                })
                .ToList();

            dgvHoaDonBan.DataSource = hd;
        }

        // ================= LẬP HÓA ĐƠN =================
        private void pcbLapHoaDon_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLapHoaDon);

            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm())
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

            //  CHƯA CHỌN
            if (dgvHoaDonBan.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để sửa!");
                return;
            }

            int id = Convert.ToInt32(dgvHoaDonBan.CurrentRow.Cells["colId"].Value);

            //  XÁC NHẬN
            if (MessageBox.Show("Bạn có muốn sửa hóa đơn này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm(id))
            {
                f.ShowDialog();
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

            //  CHƯA CHỌN
            if (dgvHoaDonBan.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xóa!");
                return;
            }

            int id = Convert.ToInt32(dgvHoaDonBan.CurrentRow.Cells["colId"].Value);

            //  XÁC NHẬN
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hóa đơn này?",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            var hd = context.HoaDonBans
                .Include(x => x.HoaDonBan_CTs)
                .FirstOrDefault(x => x.colId == id);

            if (hd != null)
            {
                if (hd.HoaDonBan_CTs != null && hd.HoaDonBan_CTs.Any())
                    context.HoaDonBan_CTs.RemoveRange(hd.HoaDonBan_CTs);

                context.HoaDonBans.Remove(hd);
                context.SaveChanges();

                MessageBox.Show("Xóa thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy hóa đơn!");
            }

            LoadHoaDon();
        }

        // ================= TÌM KIẾM =================
        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            DateTime fromDate = DateTime.Today.AddDays(-7);
            DateTime toDate = DateTime.Today;

            var hd = context.HoaDonBans
                .Include(x => x.NhanVien)
                .Include(x => x.KhachHang)
                .Include(x => x.HoaDonBan_CTs)
                .Where(r => r.NgayLap >= fromDate && r.NgayLap <= toDate)
                .Select(r => new DanhSachHoaDonBan
                {
                    colId = r.colId,
                    HoVaTenNhanVien = r.NhanVien != null ? r.NhanVien.HoVaTen : "",
                    HoVaTenKhachHang = r.KhachHang != null ? r.KhachHang.HoVaTen : "",
                    NgayLap = r.NgayLap,

                    TongTienHoaDon = r.HoaDonBan_CTs.Any()
                        ? r.HoaDonBan_CTs.Sum(ct => ct.SoLuongBan * ct.DonGiaBan)
                        : 0,

                    XemChiTiet = "Xem"
                })
                .ToList();

            dgvHoaDonBan.DataSource = hd;

            if (hd.Count == 0)
                MessageBox.Show("Không tìm thấy hóa đơn!");
        }

        // ================= DOUBLE CLICK =================
        private void dgvHoaDonBan_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvHoaDonBan.Rows[e.RowIndex].Cells["colId"].Value);

            using (HoaDonBan_CTForm f = new HoaDonBan_CTForm(id))
            {
                f.ShowDialog();
            }

            LoadHoaDon();
        }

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
                    // ===== HÓA ĐƠN =====
                    var sheetHD = wb.Worksheet("HoaDon");

                    foreach (var row in sheetHD.RowsUsed().Skip(1))
                    {
                        HoaDonBan hd = new HoaDonBan
                        {
                            NhanVienID = Convert.ToInt32(row.Cell(2).Value),
                            KhachHangID = Convert.ToInt32(row.Cell(3).Value),
                            NgayLap = DateTime.TryParse(row.Cell(4).Value.ToString(), out DateTime d)
                                        ? d
                                        : DateTime.Now,
                            GhiChuHoaDon = row.Cell(5).Value.ToString()
                        };

                        context.HoaDonBans.Add(hd);
                    }

                    context.SaveChanges();

                    // ===== CHI TIẾT =====
                    var sheetCT = wb.Worksheet("HoaDonBan_ChiTiet");

                    foreach (var row in sheetCT.RowsUsed().Skip(1))
                    {
                        HoaDonBan_CT ct = new HoaDonBan_CT
                        {
                            HoaDonID = Convert.ToInt32(row.Cell(2).Value),
                            SanPhamID = Convert.ToInt32(row.Cell(3).Value),
                            SoLuongBan = Convert.ToInt32(row.Cell(4).Value),
                            DonGiaBan = Convert.ToDecimal(row.Cell(5).Value)
                        };

                        context.HoaDonBan_CTs.Add(ct);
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
                    var hoaDon = context.HoaDonBans.ToList();
                    var chiTiet = context.HoaDonBan_CTs.ToList();

                    wb.Worksheets.Add(ToDataTable(hoaDon), "HoaDonBan");
                    wb.Worksheets.Add(ToDataTable(chiTiet), "HoaDonBan_ChiTiet");

                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
        DataTable ToDataTable<T>(List<T> list)
        {
            DataTable dt = new DataTable();
            var props = typeof(T).GetProperties();

            // Tạo cột
            foreach (var p in props)
            {
                dt.Columns.Add(p.Name);
            }

            // Thêm dòng
            foreach (var item in list)
            {
                var row = dt.NewRow();

                foreach (var p in props)
                {
                    row[p.Name] = p.GetValue(item) ?? DBNull.Value;
                }

                dt.Rows.Add(row);
            }

            return dt;
        }
    }
}