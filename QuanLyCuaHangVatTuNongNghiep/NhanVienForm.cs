using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;
using BC = BCrypt.Net.BCrypt;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class NhanVienForm : Form
    {
        QuanLyVatTuContext context = new QuanLyVatTuContext();
        bool xuLyThem = false;
        int id;
        bool dangChinhSua = false;
        private NhanVien currentUser;
        private BindingSource bindingSource = new BindingSource();

        public NhanVienForm(NhanVien user)
        {
            InitializeComponent();
            currentUser = user;

            // Thiết lập hiệu ứng Hover cho Icon
            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbHuyBo);

            this.Load += NhanVienForm_Load;

            // Đăng ký sự kiện vẽ STT và định dạng màu sắc
            dgvNhanVien.RowPostPaint += dgvNhanVien_RowPostPaint;
            dgvNhanVien.CellFormatting += dgvNhanVien_CellFormatting;
        }

        // --- PHẦN 1: QUẢN LÝ DỮ LIỆU ---

        void LoadData()
        {
            context = new QuanLyVatTuContext();
            var data = context.NhanViens.ToList();
            bindingSource.DataSource = data;
            dgvNhanVien.DataSource = bindingSource;
            CustomGridView(); // Áp dụng màu sắc cho Grid
        }

        void SetupBindings()
        {
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", true, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", true, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", true, DataSourceUpdateMode.Never);
            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", bindingSource, "TenDangNhap", true, DataSourceUpdateMode.Never);

            cboQuyenHan.DataBindings.Clear();
            cboQuyenHan.DataBindings.Add("SelectedValue", bindingSource, "QuyenHan", true, DataSourceUpdateMode.Never);
            cboLoaiNhanVien.DataBindings.Clear();
            cboLoaiNhanVien.DataBindings.Add("SelectedValue", bindingSource, "LoaiNhanVien", true, DataSourceUpdateMode.Never);
        }

        void BatTatChucNang(bool giaTri)
        {
            dangChinhSua = giaTri;
            txtHoVaTen.Enabled = txtDienThoai.Enabled = txtDiaChi.Enabled = giaTri;
            txtTenDangNhap.Enabled = txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = cboLoaiNhanVien.Enabled = giaTri;

            pcbLuu.Enabled = giaTri;
            pcbLuu.BackColor = giaTri ? Color.Transparent : Color.Gray;
        }

        private void NhanVienForm_Load(object sender, EventArgs e)
        {
            // Cấu hình ComboBox
            cboQuyenHan.DataSource = new List<object>() {
                new { Text = "Quản lý", Value = true },
                new { Text = "Nhân viên", Value = false }
            };
            cboQuyenHan.DisplayMember = "Text"; cboQuyenHan.ValueMember = "Value";

            cboLoaiNhanVien.DataSource = new List<object>() {
                new { Text = "Bán lẻ", Value = "BanLe" },
                new { Text = "Bán sỉ", Value = "BanSi" }
            };
            cboLoaiNhanVien.DisplayMember = "Text"; cboLoaiNhanVien.ValueMember = "Value";

            LoadData();
            dgvNhanVien.AutoGenerateColumns = false;
            SetupBindings();
            BatTatChucNang(false);
            PhanQuyen();
        }

        // --- PHẦN 2: CÁC NÚT CHỨC NĂNG ---

        private void pcbThem_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) { MessageBox.Show("Không có quyền!"); return; }
            ActiveIcon(pcbThem);
            xuLyThem = true;
            BatTatChucNang(true);
            bindingSource.AddNew();
            txtHoVaTen.Clear(); txtDienThoai.Clear(); txtDiaChi.Clear();
            txtTenDangNhap.Clear(); txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = 0; cboLoaiNhanVien.SelectedIndex = 0;
            txtHoVaTen.Focus();
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) { MessageBox.Show("Không có quyền!"); return; }
            if (dgvNhanVien.CurrentRow == null || dgvNhanVien.CurrentRow.IsNewRow) return;

            ActiveIcon(pcbSua);
            xuLyThem = false;
            BatTatChucNang(true);
            txtMatKhau.Text = "";
            id = Convert.ToInt32(dgvNhanVien.CurrentRow.Cells["ID"].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            bindingSource.EndEdit();
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text)) { MessageBox.Show("Vui lòng nhập họ tên!"); return; }

            try
            {
                if (xuLyThem)
                {
                    NhanVien nv = new NhanVien
                    {
                        HoVaTen = txtHoVaTen.Text,
                        DienThoai = txtDienThoai.Text,
                        DiaChi = txtDiaChi.Text,
                        TenDangNhap = txtTenDangNhap.Text,
                        MatKhau = BC.HashPassword(txtMatKhau.Text),
                        QuyenHan = (bool)cboQuyenHan.SelectedValue,
                        LoaiNhanVien = cboLoaiNhanVien.SelectedValue.ToString()
                    };
                    context.NhanViens.Add(nv);
                }
                else
                {
                    var nv = context.NhanViens.Find(id);
                    if (nv != null)
                    {
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        nv.TenDangNhap = txtTenDangNhap.Text;
                        nv.QuyenHan = (bool)cboQuyenHan.SelectedValue;
                        nv.LoaiNhanVien = cboLoaiNhanVien.SelectedValue.ToString();
                        if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                            nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                    }
                }
                context.SaveChanges();
                MessageBox.Show("Lưu thành công!");
                pcbHuyBo_Click(sender, e);
            }
            catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin()) { MessageBox.Show("Không có quyền!"); return; }
            if (dgvNhanVien.CurrentRow == null || dgvNhanVien.CurrentRow.IsNewRow) return;

            ActiveIcon(pcbXoa);
            var cellId = dgvNhanVien.CurrentRow.Cells["ID"].Value;
            var cellTenDN = dgvNhanVien.CurrentRow.Cells["TenDangNhap"].Value;

            if (cellId == null || cellTenDN == null) return;
            id = Convert.ToInt32(cellId);
            string tenDN = cellTenDN.ToString();

            if (tenDN == currentUser.TenDangNhap) { MessageBox.Show("Không thể tự xóa chính mình!"); return; }

            string lyDo = Microsoft.VisualBasic.Interaction.InputBox("Lý do xóa:", "Xác nhận", "Nghỉ việc");
            if (string.IsNullOrWhiteSpace(lyDo)) return;

            if (MessageBox.Show("Xác nhận xóa?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                var nv = context.NhanViens.Find(id);
                if (nv != null)
                {
                    context.HoaDonBans.RemoveRange(context.HoaDonBans.Where(h => h.NhanVienID == id));
                    context.NhanViens.Remove(nv);
                    context.SaveChanges();
                    LoadData();
                }
            }
        }

        // --- PHẦN 3: GIAO DIỆN & MÀU SẮC (UI/UX) ---

        void CustomGridView()
        {
            dgvNhanVien.BorderStyle = BorderStyle.None;
            dgvNhanVien.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvNhanVien.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvNhanVien.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvNhanVien.BackgroundColor = Color.White;

            dgvNhanVien.EnableHeadersVisualStyles = false;
            dgvNhanVien.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvNhanVien.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvNhanVien.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhanVien.ColumnHeadersHeight = 35;
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvNhanVien.Columns[e.ColumnIndex].DataPropertyName == "QuyenHan" && e.Value != null)
            {
                bool isAdmin = Convert.ToBoolean(e.Value);
                e.Value = isAdmin ? "Quản lý" : "Nhân viên";
                e.CellStyle.ForeColor = isAdmin ? Color.Red : Color.Green; // Màu sắc phân biệt quyền
                e.FormattingApplied = true;
            }
        }

        private void dgvNhanVien_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            // Vẽ số thứ tự tự động
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();
            var centerFormat = new StringFormat() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            ActiveIcon(pcbNhap);
            OpenFileDialog openFileDiaLog = new OpenFileDialog();
            openFileDiaLog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDiaLog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDiaLog.Multiselect = true;

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            // Đọc dòng tiêu đề đầu tiên
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else // Đọc các dòng nội dung (các dòng tiếp theo)
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                // Kiểm tra nếu dòng đó trống thì bỏ qua
                                if (r["TenDangNhap"] == null || string.IsNullOrWhiteSpace(r["TenDangNhap"].ToString()))
                                    continue;

                                NhanVien nv = new NhanVien
                                {
                                    HoVaTen = r["HoVaTen"]?.ToString() ?? "",
                                    DienThoai = r["DienThoai"]?.ToString() ?? "",
                                    DiaChi = r["DiaChi"]?.ToString() ?? "",
                                    TenDangNhap = r["TenDangNhap"]?.ToString() ?? "",

                                    // Mặc định mật khẩu là 123 nếu trong file Excel để trống
                                    MatKhau = BC.HashPassword(r["MatKhau"]?.ToString() ?? "123"),

                                    // Chống lỗi khi cột QuyenHan trong Excel không phải true/false chuẩn
                                    QuyenHan = r["QuyenHan"] != DBNull.Value && Convert.ToBoolean(r["QuyenHan"]),

                                    // Gán loại nhân viên
                                    LoaiNhanVien = r["LoaiNhanVien"]?.ToString() ?? "BanLe"
                                };

                                context.NhanViens.Add(nv);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            NhanVienForm_Load(sender, e);
                        }
                        if (firstRow)
                        {
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                        }
                    }

                }
                catch (Exception ex)
                {
                    {
                        MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    }
                }
            }
        }
        

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            bindingSource.CancelEdit();
            BatTatChucNang(false);
            LoadData();
        }

        // --- HELPER METHODS ---
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.MouseEnter += (s, e) => { if (pcb.Enabled) { pcb.BackColor = Color.LightSkyBlue; pcb.Padding = new Padding(3); } };
            pcb.MouseLeave += (s, e) => { pcb.BackColor = Color.Transparent; pcb.Padding = new Padding(0); };
        }

        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls) if (c is PictureBox p) p.BackColor = Color.Transparent;
            current.BackColor = Color.LightSkyBlue;
        }

        void PhanQuyen()
        {
            if (!currentUser.QuyenHan)
            {
                pcbThem.Enabled = pcbSua.Enabled = pcbXoa.Enabled = pcbNhap.Enabled = false;
                pcbThem.Image = MakeGray(pcbThem.Image);
                pcbSua.Image = MakeGray(pcbSua.Image);
                pcbXoa.Image = MakeGray(pcbXoa.Image);
            }
        }

        Image MakeGray(Image original)
        {
            if (original == null) return null;
            Bitmap bmp = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix cm = new ColorMatrix(new float[][] {
                    new float[]{.3f,.3f,.3f,0,0}, new float[]{.59f,.59f,.59f,0,0},
                    new float[]{.11f,.11f,.11f,0,0}, new float[]{0,0,0,1,0}, new float[]{0,0,0,0,1}
                });
                ImageAttributes attr = new ImageAttributes(); attr.SetColorMatrix(cm);
                g.DrawImage(original, new Rectangle(0, 0, bmp.Width, bmp.Height), 0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attr);
            }
            return bmp;
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
           // Nếu đang chỉnh sửa mà thoát, hủy bỏ thay đổi dở dang trên BindingSource
            if (dangChinhSua)
            {
                bindingSource.CancelEdit();
            }
            this.Close();
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog saveFileDiaLog = new SaveFileDialog();
            saveFileDiaLog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDiaLog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDiaLog.FileName = "DanhSachNhanVien.xlsx";

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.Add("ID", typeof(int));
                    table.Columns.Add("Họ và Tên", typeof(string));
                    table.Columns.Add("Điện thoại", typeof(string));
                    table.Columns.Add("Địa chỉ", typeof(string));
                    table.Columns.Add("Tên đăng nhập", typeof(string));
                    table.Columns.Add("Quyền hạn", typeof(string));
                    table.Columns.Add("Loại nhân viên", typeof(string));

                    var listNV = context.NhanViens.ToList();
                    foreach (var p in listNV)
                    {
                        table.Rows.Add(
                            p.ID,
                            p.HoVaTen,
                            p.DienThoai,
                            p.DiaChi,
                            p.TenDangNhap,
                            p.QuyenHan ? "Quản lý" : "Nhân viên", // Chuyển bool thành chữ
                            p.LoaiNhanVien
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhanVien");
                        sheet.Columns().AdjustToContents(); // Tự động căn chỉnh độ rộng cột
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Xuất dữ liệu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        

            
    }
}
