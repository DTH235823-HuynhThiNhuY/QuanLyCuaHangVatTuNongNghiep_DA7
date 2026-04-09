using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using static QuanLyCuaHangVatTuNongNghiep.Data.HoaDonBan_CT;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class HoaDonBan_CTForm : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        private NhanVien currentUser;
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public HoaDonBan_CTForm(int maHoaDon = 0)
        {
            InitializeComponent();
            id = maHoaDon;

            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbInHoaDon);
            StyleIcon(pcbXacNhanBan);
        }
        void KiemTraQuyenBanHang()
        {
            if (currentUser.QuyenHan) return; // admin OK hết

            if (currentUser.LoaiNhanVien == "BanLe")
            {
                // chỉ bán lẻ
                cboLoaiHoaDon.SelectedItem = "Bán lẻ";
            }
            else if (currentUser.LoaiNhanVien == "BanSi")
            {
                // chỉ bán sỉ
                cboLoaiHoaDon.SelectedItem = "Bán sỉ";
            }
        }
        // ================= LOAD COMBO =================
        void LoadCombo()
        {
            cboNhanVien.DataSource = context.NhanViens.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";

            cboKhachHang.DataSource = context.KhachHangs.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";

            cboSanPham.DataSource = context.SanPhams.ToList();
            cboSanPham.ValueMember = "colId";
            cboSanPham.DisplayMember = "TenSanPham";
        }

        // ================= LOAD =================
        private void HoaDonBan_CTForm_Load(object sender, EventArgs e)
        {
            LoadCombo();
            PhanQuyenUI();
            KiemTraQuyenBanHang();

            dgvHoaDonBan_CT.AutoGenerateColumns = false;

            if (id != 0)
            {
                var hoaDon = context.HoaDonBans.Find(id);

                if (hoaDon != null)
                {
                    cboNhanVien.SelectedValue = hoaDon.NhanVienID;
                    cboKhachHang.SelectedValue = hoaDon.KhachHangID;
                    txtGhiChuHoaDon.Text = hoaDon.GhiChuHoaDon;
                }

                var ct = context.HoaDonBan_CTs
                    .Where(r => r.HoaDonID == id)
                    .Select(r => new DanhSachHoaDon_ChiTiet
                    {
                        colId = r.colId,
                        HoaDonID = r.HoaDonID,
                        SanPhamID = r.SanPhamID,
                        TenSanPham = r.SanPham.TenSanPham,
                        SoLuongBan = r.SoLuongBan,
                        DonGiaBan = r.DonGiaBan,
                        ThanhTien = r.SoLuongBan * r.DonGiaBan
                    }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }

            dgvHoaDonBan_CT.DataSource = hoaDonChiTiet;
        }


        // ================= XÓA =================
        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonBan_CT.CurrentRow == null)
            {
                MessageBox.Show("Chọn sản phẩm để xóa!");
                return;
            }

            int maSP = Convert.ToInt32(dgvHoaDonBan_CT.CurrentRow.Cells["SanPhamID"].Value);

            var ct = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (ct != null)
            {
                hoaDonChiTiet.Remove(ct);
                MessageBox.Show("Đã xóa!");
            }
        }


        // ================= LƯU =================
        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Chưa có sản phẩm!");
                return;
            }

            if (cboNhanVien.SelectedValue == null || cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Chọn NV + KH!");
                return;
            }
            string loaiHoaDon = cboLoaiHoaDon.SelectedItem.ToString();

            if (!currentUser.QuyenHan)
            {
                if (currentUser.LoaiNhanVien == "BanLe" && loaiHoaDon == "Bán sỉ")
                {
                    MessageBox.Show("Bạn không được phép bán sỉ!");
                    return;
                }

                if (currentUser.LoaiNhanVien == "BanSi" && loaiHoaDon == "Bán lẻ")
                {
                    MessageBox.Show("Bạn không được phép bán lẻ!");
                    return;
                }
            }

            HoaDonBan hd;

            if (id != 0)
                hd = context.HoaDonBans.Find(id);
            else
            {
                hd = new HoaDonBan();
                context.HoaDonBans.Add(hd);
            }

            hd.NhanVienID = (int)cboNhanVien.SelectedValue;
            hd.KhachHangID = (int)cboKhachHang.SelectedValue;
            hd.NgayLap = DateTime.Now;
            hd.GhiChuHoaDon = txtGhiChuHoaDon.Text;

            context.SaveChanges();

            int idHD = hd.colId;

            // ===== HOÀN KHO CŨ =====
            var old = context.HoaDonBan_CTs.Where(x => x.HoaDonID == idHD).ToList();

            foreach (var item in old)
            {
                var kho = context.KhoHangs.FirstOrDefault(x => x.SanPhamID == item.SanPhamID);
                if (kho != null)
                    kho.SoLuongTon += item.SoLuongBan;
            }

            context.HoaDonBan_CTs.RemoveRange(old);

            // ===== THÊM MỚI =====
            foreach (var item in hoaDonChiTiet)
            {
                var kho = context.KhoHangs.FirstOrDefault(x => x.SanPhamID == item.SanPhamID);

                if (kho == null || kho.SoLuongTon < item.SoLuongBan)
                {
                    MessageBox.Show($"Không đủ hàng: {item.TenSanPham}");
                    return;
                }

                kho.SoLuongTon -= item.SoLuongBan;
                kho.NgayCapNhat = DateTime.Now;

                context.HoaDonBan_CTs.Add(new HoaDonBan_CT
                {
                    HoaDonID = idHD,
                    SanPhamID = item.SanPhamID,
                    SoLuongBan = item.SoLuongBan,
                    DonGiaBan = item.DonGiaBan
                });
            }

            context.SaveChanges();

            MessageBox.Show("Lưu thành công!");
            this.Close();
        }


        private void pcbXacNhanBan_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Chọn sản phẩm!");
                return;
            }

            int maSP = (int)cboSanPham.SelectedValue;
            int soLuong = (int)numSoLuongBan.Value;
            decimal donGia = numDonGiaBan.Value;

            var kho = context.KhoHangs.FirstOrDefault(x => x.SanPhamID == maSP);

            if (kho == null || kho.SoLuongTon < soLuong)
            {
                MessageBox.Show("Không đủ hàng!");
                return;
            }

            var ct = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSP);

            if (ct != null)
            {
                ct.SoLuongBan += soLuong;
                ct.DonGiaBan = donGia;
                ct.ThanhTien = ct.SoLuongBan * ct.DonGiaBan;
            }
            else
            {
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    HoaDonID = id,
                    SanPhamID = maSP,
                    TenSanPham = cboSanPham.Text,
                    SoLuongBan = soLuong,
                    DonGiaBan = donGia,
                    ThanhTien = soLuong * donGia
                });
            }

            dgvHoaDonBan_CT.Refresh();
        }


        // ================= ICON =================
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            pcb.MouseEnter += (s, e) =>
            {
                pcb.BackColor = Color.FromArgb(0, 120, 215);
                pcb.Padding = new Padding(3);
            };

            pcb.MouseLeave += (s, e) =>
            {
                pcb.BackColor = Color.Transparent;
                pcb.Padding = new Padding(0);
            };

            pcb.MouseDown += (s, e) =>
            {
                pcb.BackColor = Color.FromArgb(0, 150, 136);
            };

            pcb.MouseUp += (s, e) =>
            {
                pcb.BackColor = Color.FromArgb(0, 120, 215);
            };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
                if (c is PictureBox pcb)
                    pcb.BackColor = Color.Transparent;

            current.BackColor = Color.FromArgb(0, 120, 215);
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            this.Close();
        }

        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null) return;

            int idSP = (int)cboSanPham.SelectedValue;
            var sp = context.SanPhams.Find(idSP);

            if (sp == null) return;

            string loaiHoaDon = cboLoaiHoaDon.SelectedItem?.ToString();

            if (loaiHoaDon == "Bán sỉ")
                numDonGiaBan.Value = sp.GiaBanSi;
            else
                numDonGiaBan.Value = sp.GiaBanLe;
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Excel|*.xlsx";

            if (open.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook(open.FileName))
                {
                    var sheet = wb.Worksheet("HoaDonBan_ChiTiet");

                    hoaDonChiTiet.Clear();

                    foreach (var row in sheet.RowsUsed().Skip(1))
                    {
                        hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                        {
                            colId = 0,
                            HoaDonID = id,
                            SanPhamID = Convert.ToInt32(row.Cell(1).Value),
                            TenSanPham = row.Cell(2).Value.ToString(),
                            SoLuongBan = Convert.ToInt32(row.Cell(3).Value),
                            DonGiaBan = Convert.ToDecimal(row.Cell(4).Value),
                            ThanhTien = Convert.ToDecimal(row.Cell(3).Value)
                                        * Convert.ToDecimal(row.Cell(4).Value)
                        });
                    }
                }

                dgvHoaDonBan_CT.Refresh();
                MessageBox.Show("Import thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi import: " + ex.Message);
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Excel|*.xlsx";

            if (save.ShowDialog() != DialogResult.OK) return;

            try
            {
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("HoaDonBan_ChiTiet");

                    // HEADER
                    ws.Cell(1, 1).Value = "SanPhamID";
                    ws.Cell(1, 2).Value = "TenSanPham";
                    ws.Cell(1, 3).Value = "SoLuongBan";
                    ws.Cell(1, 4).Value = "DonGiaBan";
                    ws.Cell(1, 5).Value = "ThanhTien";

                    int row = 2;

                    foreach (var item in hoaDonChiTiet)
                    {
                        ws.Cell(row, 1).Value = item.SanPhamID;
                        ws.Cell(row, 2).Value = item.TenSanPham ?? "";
                        ws.Cell(row, 3).Value = item.SoLuongBan;
                        ws.Cell(row, 4).Value = Convert.ToDecimal(item.DonGiaBan);
                        ws.Cell(row, 5).Value = Convert.ToDecimal(item.ThanhTien);

                        row++;
                    }


                    ws.Columns().AdjustToContents();
                    ws.RangeUsed().Style.Border.OutsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;
                    ws.RangeUsed().Style.Border.InsideBorder = ClosedXML.Excel.XLBorderStyleValues.Thin;

                    wb.SaveAs(save.FileName);
                }

                MessageBox.Show("Xuất Excel thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
            }
        }
        void PhanQuyenUI()
        {
            if (currentUser == null) return;

            if (!currentUser.QuyenHan) // không phải admin
            {
                pcbNhap.Visible = false;
                pcbXuat.Visible = false;
                pcbXoa.Visible = false;
            }

            // Khóa luôn combobox loại hóa đơn nếu bị giới hạn
            if (currentUser.LoaiNhanVien == "BanLe" || currentUser.LoaiNhanVien == "BanSi")
            {
                cboLoaiHoaDon.Enabled = false;
            }
        }
        private void cboLoaiHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboSanPham_SelectionChangeCommitted(null, null);
        }
    }
}
        
