using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using QuanLyCuaHangVatTuNongNghiep.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class KhachHangForm : Form
    {
        public KhachHangForm()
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
        private BindingSource bindingSource = new BindingSource();
        private void BatTatChucNang(bool giaTri)
        {
            dangChinhSua = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            pcbLuu.BackColor = giaTri ? Color.Transparent : Color.Gray;
        }
      
        private void KhachHangForm_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            
            List<KhachHang> kh = context.KhachHangs.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;

            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);

            dgvKhachHang.AutoGenerateColumns = false;
            dgvKhachHang.DataSource = bindingSource;

            

           

        }
        void LoadData()
        {
            context = new QuanLyVatTuContext();
            var data = context.NhanViens.ToList();
            bindingSource.DataSource = data;
            dgvKhachHang.DataSource = bindingSource;
            CustomGridView(); // Áp dụng màu sắc cho Grid
        }
        void CustomGridView()
        {
            dgvKhachHang.BorderStyle = BorderStyle.None;
            dgvKhachHang.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 239, 249);
            dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKhachHang.DefaultCellStyle.SelectionBackColor = Color.DarkTurquoise;
            dgvKhachHang.DefaultCellStyle.SelectionForeColor = Color.WhiteSmoke;
            dgvKhachHang.BackgroundColor = Color.White;

            dgvKhachHang.EnableHeadersVisualStyles = false;
            dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvKhachHang.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 25, 72);
            dgvKhachHang.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhachHang.ColumnHeadersHeight = 35;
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
                                KhachHang kh = new KhachHang();
                                kh.HoVaTen = r["HoVaTen"].ToString();
                                kh.DienThoai = r["DienThoai"].ToString();
                                kh.DiaChi = r["DiaChi"].ToString();

                                context.KhachHangs.Add(kh);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            KhachHangForm_Load(sender, e);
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

            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();

            txtHoVaTen.Focus();
        }

        private void pcbXoa_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu, không thể xóa!");
                return;
            }
            ActiveIcon(pcbXoa);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }


            if (MessageBox.Show("Xác nhận xóa khách hàng " + txtHoVaTen.Text + "?",
                "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvKhachHang.CurrentRow.Cells["ID"].Value);

                KhachHang kh = context.KhachHangs.Find(id);

                if (kh != null)
                {
                    context.KhachHangs.Remove(kh);
                    context.SaveChanges();
                }

                KhachHangForm_Load(sender, e);
            }
        }

        private void pcbSua_Click(object sender, EventArgs e)
        {
            if (dangChinhSua)
            {
                MessageBox.Show("Đang nhập dữ liệu, không thể sửa!");
                return;
            }
            ActiveIcon(pcbSua);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }


            if (dgvKhachHang.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvKhachHang.SelectedRows[0].Cells["ID"].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }


            string sdt = txtDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
                MessageBox.Show("Vui lòng nhập họ tên");
            else if (sdt.Length != 10 || !sdt.StartsWith("0") || !sdt.All(char.IsDigit))
                MessageBox.Show("SĐT không hợp lệ");
            else
            {
                if (xuLyThem)
                {
                    KhachHang kh = new KhachHang
                    {
                        HoVaTen = txtHoVaTen.Text,
                        DienThoai = sdt,
                        DiaChi = txtDiaChi.Text
                    };

                    context.KhachHangs.Add(kh);
                }
                else
                {
                    var kh = context.KhachHangs.Find(id);
                    if (kh != null)
                    {
                        kh.HoVaTen = txtHoVaTen.Text;
                        kh.DienThoai = sdt;
                        kh.DiaChi = txtDiaChi.Text;
                    }
                }

                context.SaveChanges();
                KhachHangForm_Load(sender, e);
            }
        }

        private void pcbThoat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThoat);
            this.Close();
        }

        private void pcbTimKiem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbTimKiem);
            BatTatChucNang(true);
            pcbLuu.Enabled = false;
            txtDiaChi.Enabled = false;
            string timten = txtHoVaTen.Text.Trim();
            string timsdt = txtDienThoai.Text.Trim();
            if (timten == "" && timsdt == "")
            {
                MessageBox.Show("Vui lòng nhập thông tin tìm kiếm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            // 3. Thực hiện truy vấn tìm kiếm

            var ketQua = context.KhachHangs
        .Where(kh =>
            (kh.HoVaTen != null && kh.HoVaTen.Contains(timten)) ||
            (kh.DienThoai != null && kh.DienThoai.Contains(timsdt))
        )
        .ToList();

            // 4. Hiển thị kết quả lên DataGridView
            // Tạo BindingSource mới để không ảnh hưởng đến luồng dữ liệu cũ hoặc dùng lại cái cũ tùy logic
            BindingSource bindingSourceSearch = new BindingSource();
            bindingSourceSearch.DataSource = ketQua;

            // Gán lại nguồn dữ liệu
            dgvKhachHang.DataSource = bindingSourceSearch;

            // 5.  Xóa binding cũ của các textbox để tránh lỗi binding nếu danh sách thay đổi đột ngột
            txtHoVaTen.DataBindings.Clear();
            txtDienThoai.DataBindings.Clear();
            txtDiaChi.DataBindings.Clear();

            // Bind lại dữ liệu theo danh sách tìm được (để khi click vào dòng trong grid, textbox nhảy theo)
            txtHoVaTen.DataBindings.Add("Text", bindingSourceSearch, "HoVaTen", false, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Add("Text", bindingSourceSearch, "DienThoai", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Add("Text", bindingSourceSearch, "DiaChi", false, DataSourceUpdateMode.Never);
        }

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            KhachHangForm_Load(sender, e);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();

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

                    table.Columns.AddRange(new DataColumn[4]{
                 new DataColumn("ID", typeof(int)),
                 new DataColumn("HoVaTen", typeof(string)),
                 new DataColumn("DienThoai", typeof(string)),
                 new DataColumn("DiaChi", typeof(string))

             });
                    var khachHang = context.KhachHangs.ToList();
                    if (khachHang != null)
                    {
                        foreach (var p in khachHang)
                        {
                            table.Rows.Add(p.ID, p.HoVaTen, p.DienThoai, p.DiaChi);
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ra tập tin Excel thành công", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
    }
}
