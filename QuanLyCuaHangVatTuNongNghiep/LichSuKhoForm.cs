using ClosedXML.Excel;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class LichSuKhoForm : Form
    {
        public LichSuKhoForm()
        {
            InitializeComponent();
            StyleIcon(pcbThem);
            StyleIcon(pcbSua);
            StyleIcon(pcbXoa);
            StyleIcon(pcbLuu);
            StyleIcon(pcbTimKiem);
            StyleIcon(pcbNhap);
            StyleIcon(pcbXuat);
            StyleIcon(pcbThoat);
            StyleIcon(pcbHuyBo);
        }
        QuanLyVatTuContext context = new QuanLyVatTuContext(); //Khởi tạo biến ngữ cảnh CSDL
        bool xuLyThem = false; // kiểm tra có nhấn vao nút Thêm hay không?
        int id; // Lấy mã loại sản phẩm (dùng cho sửa và xóa)
        bool dangTimKiem = false;
        bool dangChinhSua = false;
        BindingSource bs = new BindingSource();
        Image MakeGray(Image original)
        {
            Bitmap bmp = new Bitmap(original.Width, original.Height);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                ColorMatrix colorMatrix = new ColorMatrix(new float[][]
                {
            new float[] {0.3f, 0.3f, 0.3f, 0, 0},
            new float[] {0.59f, 0.59f, 0.59f, 0, 0},
            new float[] {0.11f, 0.11f, 0.11f, 0, 0},
            new float[] {0, 0, 0, 1, 0},
            new float[] {0, 0, 0, 0, 1}
                });

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix);

                g.DrawImage(original,
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, original.Width, original.Height,
                    GraphicsUnit.Pixel,
                    attributes);
            }

            return bmp;
        }
        void StyleIcon(PictureBox pcb)
        {
            pcb.Cursor = Cursors.Hand;
            pcb.SizeMode = PictureBoxSizeMode.Zoom;
            pcb.BackColor = Color.Transparent;

            // Hover vào
            pcb.MouseEnter -= Pcb_MouseEnter;
            pcb.MouseLeave -= Pcb_MouseLeave;
            pcb.MouseDown -= Pcb_MouseDown;
            pcb.MouseUp -= Pcb_MouseUp;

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
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 150, 136);
        }

        private void Pcb_MouseUp(object sender, MouseEventArgs e)
        {
            PictureBox pcb = sender as PictureBox;
            pcb.BackColor = Color.FromArgb(0, 120, 215);
        }
        void ActiveIcon(PictureBox current)
        {
            foreach (Control c in this.Controls)
            {
                if (c is PictureBox pcb)
                {
                    pcb.BackColor = Color.Transparent;
                }
            }

            current.BackColor = Color.FromArgb(0, 120, 215);
        }
        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            xuLyThem = true;
            BatTatChucNang(true);

            cboSanPham.SelectedIndex = -1;
            cboLoaiGiaoDich.SelectedIndex = -1;
            numSoLuong.Value = 0;
            dtpNgayGiaoDich.Value = DateTime.Now;
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu! Không thể xóa");
                return;
            }

            ActiveIcon(pcbXoa);

            if (dgvLichSuKho.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            if (MessageBox.Show("Xóa dữ liệu?", "Xóa",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvLichSuKho.CurrentRow.Cells["colId"].Value);

                var x = context.LichSuKhos.Find(id);
                if (x != null)
                {
                    context.LichSuKhos.Remove(x);
                    context.SaveChanges();
                }

                LoadData();
            }
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu! Không thể xóa");
                return;
            }

            ActiveIcon(pcbSua);

            if (dgvLichSuKho.CurrentRow == null)
            {
                MessageBox.Show("Chọn dữ liệu!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvLichSuKho.CurrentRow.Cells["colId"].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            ActiveIcon(pcbLuu);

            if (cboSanPham.SelectedValue == null || string.IsNullOrEmpty(cboLoaiGiaoDich.Text))
            {
                MessageBox.Show("Nhập đầy đủ thông tin!");
                return;
            }

            int spID = Convert.ToInt32(cboSanPham.SelectedValue);

            if (numSoLuong.Value <= 0)
            {
                MessageBox.Show("Số lượng phải > 0!");
                return;
            }



            if (xuLyThem)
            {
                context.LichSuKhos.Add(new LichSuKho
                {
                    SanPhamID = spID,
                    LoaiGiaoDich = cboLoaiGiaoDich.Text,
                    SoLuong = (int)numSoLuong.Value,
                    NgayGiaoDich = dtpNgayGiaoDich.Value,

                });
            }
            else
            {
                var x = context.LichSuKhos.Find(id);
                if (x != null)
                {
                    x.SanPhamID = spID;
                    x.LoaiGiaoDich = cboLoaiGiaoDich.Text;
                    x.SoLuong = (int)numSoLuong.Value;
                    x.NgayGiaoDich = dtpNgayGiaoDich.Value;

                }
            }

            context.SaveChanges();
            LoadData();
            BatTatChucNang(false);

            MessageBox.Show("Lưu thành công!");
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);

            string loai = cboLoaiGiaoDich.Text;

            var kq = context.LichSuKhos
                .Where(x => loai == "" || x.LoaiGiaoDich.Contains(loai))
                .Select(x => new
                {
                    x.colId,
                    TenSanPham = x.SanPham != null ? x.SanPham.TenSanPham : "",
                    x.LoaiGiaoDich,
                    x.SoLuong,
                    x.NgayGiaoDich
                }).ToList();

            bs.DataSource = kq;
            dgvLichSuKho.DataSource = bs;

            if (kq.Count == 0)
                MessageBox.Show("Không tìm thấy!");
        }

        private void pcbNhap_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbNhap);

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            OpenFileDialog openFileDiaLog = new OpenFileDialog();
            openFileDiaLog.Title = "Nhập dữ liệu từ tập tin Excel";
            openFileDiaLog.Filter = "Tập tin Excel|*.xls;*.xlsx";

            if (openFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    using (XLWorkbook workbook = new XLWorkbook(openFileDiaLog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "";

                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = "1:" + row.LastCellUsed().Address.ColumnNumber;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }

                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int i = 0;

                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][i] = cell.Value.ToString();
                                    i++;
                                }
                            }
                        }
                    }

                    // kiểm tra cấu trúc file
                    if (!table.Columns.Contains("SanPhamID") ||
                        !table.Columns.Contains("LoaiGiaoDich") ||
                        !table.Columns.Contains("SoLuong") ||
                        !table.Columns.Contains("NgayGiaoDich"))
                    {
                        MessageBox.Show("File Excel không đúng định dạng!");
                        return;
                    }

                    int dem = 0;

                    foreach (DataRow r in table.Rows)
                    {
                        int.TryParse(r["SanPhamID"]?.ToString(), out int spID);
                        int.TryParse(r["SoLuong"]?.ToString(), out int soLuong);

                        if (spID == 0 || soLuong <= 0)
                            continue;

                        DateTime ngayGD;
                        if (!DateTime.TryParse(r["NgayGiaoDich"]?.ToString(), out ngayGD))
                        {
                            ngayGD = DateTime.Now;
                        }

                        LichSuKho ls = new LichSuKho
                        {
                            SanPhamID = spID,
                            LoaiGiaoDich = r["LoaiGiaoDich"]?.ToString(),
                            SoLuong = soLuong,
                            NgayGiaoDich = ngayGD
                        };

                        context.LichSuKhos.Add(ls);
                        dem++;
                    }

                    context.SaveChanges();

                    MessageBox.Show("Đã nhập thành công " + dem + " dòng",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);

            SaveFileDialog saveFileDiaLog = new SaveFileDialog();
            saveFileDiaLog.Title = "Xuất dữ liệu ra tập tin Excel";
            saveFileDiaLog.Filter = "Tập tin Excel|*.xlsx";

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[5]{
                new DataColumn("ID", typeof(int)),
                new DataColumn("SanPhamID", typeof(int)),
                new DataColumn("LoaiGiaoDich", typeof(string)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("NgayGiaoDich", typeof(DateTime))
            });

                    var lichSu = context.LichSuKhos.ToList();

                    if (lichSu != null)
                    {
                        foreach (var x in lichSu)
                        {
                            table.Rows.Add(
                                x.colId,
                                x.SanPhamID,
                                x.LoaiGiaoDich,
                                x.SoLuong,
                                x.NgayGiaoDich
                            );
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LichSuKho");
                        sheet.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu lịch sử kho thành công",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            LoadData();
            BatTatChucNang(false);
        }

        private void LichSuKhoForm_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            dgvLichSuKho.AutoGenerateColumns = false;

            cboSanPham.DataSource = context.SanPhams.ToList();
            cboSanPham.DisplayMember = "TenSanPham";
            cboSanPham.ValueMember = "colId";

            cboLoaiGiaoDich.Items.AddRange(new string[] { "Nhập", "Xuất" });

            LoadData();
        }
        void LoadData()
        {
            var data = context.LichSuKhos
                .Select(x => new
                {
                    x.colId,
                    x.SanPhamID,
                    TenSanPham = x.SanPham != null ? x.SanPham.TenSanPham : "",
                    x.LoaiGiaoDich,
                    x.SoLuong,
                    x.NgayGiaoDich
                }).ToList();

            bs.DataSource = data;
            dgvLichSuKho.DataSource = bs;
        }
        void BatTatChucNang(bool gt)
        {

            dangChinhSua = gt;

            cboSanPham.Enabled = gt;
            cboLoaiGiaoDich.Enabled = gt;
            numSoLuong.Enabled = gt;
            dtpNgayGiaoDich.Enabled = gt;

            pcbLuu.Enabled = gt;



            pcbLuu.BackColor = gt ? Color.Transparent : Color.Gray;
        }

        private void dgvLichSuKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvLichSuKho.CurrentRow == null) return;

            id = Convert.ToInt32(dgvLichSuKho.CurrentRow.Cells["colId"].Value);

            var x = context.LichSuKhos.Find(id);
            if (x != null)
            {
                cboSanPham.SelectedValue = x.SanPhamID;
                cboLoaiGiaoDich.Text = x.LoaiGiaoDich;
                numSoLuong.Value = x.SoLuong;
                dtpNgayGiaoDich.Value = x.NgayGiaoDich;

            }
        }

        private void dgvLichSuKho_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            void FormatGrid()
            {
                dgvLichSuKho.EnableHeadersVisualStyles = false;
                dgvLichSuKho.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 120, 215);
                dgvLichSuKho.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgvLichSuKho.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                dgvLichSuKho.DefaultCellStyle.Font = new Font("Segoe UI", 10);
                dgvLichSuKho.RowTemplate.Height = 30;

                dgvLichSuKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvLichSuKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvLichSuKho.MultiSelect = false;

                dgvLichSuKho.BorderStyle = BorderStyle.None;
                dgvLichSuKho.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

                dgvLichSuKho.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
            }
        }
    }

}
