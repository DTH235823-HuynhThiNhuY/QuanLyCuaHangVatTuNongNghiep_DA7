using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonMua_CT;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonMua_CTForm : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        int id;
        BindingList<DanhSachHoaDonMua_ChiTiet> hoaDonChiTiet
            = new BindingList<DanhSachHoaDonMua_ChiTiet>();

        public HoaDonMua_CTForm(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;

            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbInHoaDon);
            StyleIcon(pcbXacNhanMua);

        }

        // ================= LOAD COMBO =================
        void LoadCombo()
        {
            cboNhanVien.DataSource = context.NhanViens.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";

            cboNhaCungCap.DataSource = context.NhaCungCaps.ToList();
            cboNhaCungCap.ValueMember = "ID";
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";

            cboSanPham.DataSource = context.SanPhams.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";
        }

        // ================= LOAD =================
        private void HoaDonMua_CTForm_Load(object sender, EventArgs e)
        {
            LoadCombo();
            dgvHoaDonMua_CT.AutoGenerateColumns = false;

            if (id != 0)
            {
                var hd = context.HoaDonMuas.Find(id);

                if (hd != null)
                {
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboNhaCungCap.SelectedValue = hd.NhaCungCapID;
                    txtGhiChu.Text = hd.GhiChu;
                }

                var ct = context.HoaDonMua_CTs
                    .Where(x => x.HoaDonMuaID == id)
                    .Select(x => new DanhSachHoaDonMua_ChiTiet
                    {
                        colId = x.colId,
                        HoaDonMuaID = x.HoaDonMuaID,
                        SanPhamID = x.SanPhamID,
                        TenSanPham = x.SanPham.TenSanPham,
                        SoLuongMua = x.SoLuongMua,
                        DonGiaMua = x.DonGiaMua,
                        ThanhTien = x.SoLuongMua * x.DonGiaMua
                    }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDonMua_ChiTiet>(ct);
            }

            dgvHoaDonMua_CT.DataSource = hoaDonChiTiet;
        }




        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXoa);

            if (dgvHoaDonMua_CT.CurrentRow == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int maSP = Convert.ToInt32(
                dgvHoaDonMua_CT.CurrentRow.Cells["SanPhamID"].Value);

            var item = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (item != null)
            {
                hoaDonChiTiet.Remove(item);
                MessageBox.Show("Đã xóa!");
            }
        }

        // ================= LƯU =================
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);

            // ===== VALIDATE =====
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int maSP = (int)cboSanPham.SelectedValue;

            if (numSoLuongMua.Value <= 0 || numDonGiaMua.Value <= 0)
            {
                MessageBox.Show("Số lượng và đơn giá phải > 0!");
                return;
            }

            // ===== THÊM / CẬP NHẬT LIST =====
            var item = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (item != null)
            {
                // cập nhật nếu đã tồn tại
                item.SoLuongMua = (int)numSoLuongMua.Value;
                item.DonGiaMua = numDonGiaMua.Value;
                item.ThanhTien = item.SoLuongMua * item.DonGiaMua;
            }
            else
            {
                // thêm mới
                hoaDonChiTiet.Add(new DanhSachHoaDonMua_ChiTiet
                {
                    colId = 0,
                    HoaDonMuaID = id,
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuongMua = (int)numSoLuongMua.Value,
                    DonGiaMua = numDonGiaMua.Value,
                    ThanhTien = numSoLuongMua.Value * numDonGiaMua.Value
                });
            }

            dgvHoaDonMua_CT.Refresh();

            // ===== CHƯA LƯU DB NẾU CHƯA CHỌN NV/NCC =====
            if (cboNhanVien.SelectedValue == null || cboNhaCungCap.SelectedValue == null)
            {
                MessageBox.Show("Đã thêm sản phẩm vào danh sách (chưa lưu DB)");
                return;
            }

            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm!");
                return;
            }

            // ===== LƯU DB =====
            HoaDonMua hd;

            if (id != 0)
                hd = context.HoaDonMuas.Find(id);
            else
            {
                hd = new HoaDonMua();
                context.HoaDonMuas.Add(hd);
            }

            hd.NhanVienID = (int)cboNhanVien.SelectedValue;
            hd.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;
            hd.NgayLap = DateTime.Now;
            hd.GhiChu = txtGhiChu.Text;
            hd.TongTien = hoaDonChiTiet.Sum(x => x.ThanhTien);

            context.SaveChanges();

            int idHD = hd.colId;

            // ===== XÓA CHI TIẾT CŨ =====
            var old = context.HoaDonMua_CTs.Where(x => x.HoaDonMuaID == idHD);
            context.HoaDonMua_CTs.RemoveRange(old);

            // ===== THÊM LẠI =====
            foreach (var ct in hoaDonChiTiet)
            {
                var kho = context.KhoHangs
                    .FirstOrDefault(x => x.SanPhamID == ct.SanPhamID);

                if (kho != null)
                {
                    kho.SoLuongTon += ct.SoLuongMua; // tăng kho
                    kho.NgayCapNhat = DateTime.Now;
                }

                context.HoaDonMua_CTs.Add(new HoaDonMua_CT
                {
                    HoaDonMuaID = idHD,
                    SanPhamID = ct.SanPhamID,
                    SoLuongMua = ct.SoLuongMua,
                    DonGiaMua = ct.DonGiaMua,
                    ThanhTien = ct.ThanhTien
                });
            }

            context.SaveChanges();

            MessageBox.Show("Lưu thành công!");
            this.Close();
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

                hoaDonChiTiet.Clear();

                foreach (var row in sheet.RowsUsed().Skip(1))
                {
                    hoaDonChiTiet.Add(new DanhSachHoaDonMua_ChiTiet
                    {
                        SanPhamID = Convert.ToInt32(row.Cell(1).Value),
                        TenSanPham = row.Cell(2).Value.ToString(),
                        SoLuongMua = Convert.ToInt32(row.Cell(3).Value),
                        DonGiaMua = Convert.ToDecimal(row.Cell(4).Value),
                        ThanhTien = Convert.ToDecimal(row.Cell(3).Value)
                                   * Convert.ToDecimal(row.Cell(4).Value)
                    });
                }
            }

            dgvHoaDonMua_CT.Refresh();
            MessageBox.Show("Import thành công!");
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
                var ws = wb.Worksheets.Add("HoaDonMua_CT");

                ws.Cell(1, 1).Value = "SanPhamID";
                ws.Cell(1, 2).Value = "TenSanPham";
                ws.Cell(1, 3).Value = "SoLuongMua";
                ws.Cell(1, 4).Value = "DonGiaMua";
                ws.Cell(1, 5).Value = "ThanhTien";

                int row = 2;

                foreach (var item in hoaDonChiTiet)
                {
                    ws.Cell(row, 1).Value = item.SanPhamID;
                    ws.Cell(row, 2).Value = item.TenSanPham;
                    ws.Cell(row, 3).Value = item.SoLuongMua;
                    ws.Cell(row, 4).Value = item.DonGiaMua;
                    ws.Cell(row, 5).Value = item.ThanhTien;
                    row++;
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(save.FileName);
            }

            MessageBox.Show("Xuất Excel OK!");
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

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pcbInHoaDon_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng in đang phát triển!");
        }

        private void pcbXacNhanMua_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXacNhanMua);

            // ===== VALIDATE =====
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            if (numSoLuongMua.Value <= 0)
            {
                MessageBox.Show("Số lượng phải > 0!");
                return;
            }

            if (numDonGiaMua.Value <= 0)
            {
                MessageBox.Show("Đơn giá phải > 0!");
                return;
            }

            int maSP = (int)cboSanPham.SelectedValue;

            // ===== KIỂM TRA TRÙNG =====
            var item = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (item != null)
            {
                //  Nếu đã tồn tại → cộng dồn (chuẩn nhập hàng)
                item.SoLuongMua += (int)numSoLuongMua.Value;
                item.DonGiaMua = numDonGiaMua.Value; // cập nhật giá mới
                item.ThanhTien = item.SoLuongMua * item.DonGiaMua;

                dgvHoaDonMua_CT.Refresh();
            }
            else
            {
                //  Thêm mới
                hoaDonChiTiet.Add(new DanhSachHoaDonMua_ChiTiet
                {
                    colId = 0,
                    HoaDonMuaID = id,
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuongMua = (int)numSoLuongMua.Value,
                    DonGiaMua = numDonGiaMua.Value,
                    ThanhTien = numSoLuongMua.Value * numDonGiaMua.Value
                });
            }


            numSoLuongMua.Value = 1;
            numDonGiaMua.Value = 0;

            MessageBox.Show("Đã thêm sản phẩm!");
        }

        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;

            int id = (int)cboSanPham.SelectedValue;
            var sp = context.SanPhams.Find(id);

            if (sp != null)
                numDonGiaMua.Value = sp.GiaNhap;
        }
    }
}