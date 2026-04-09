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
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class NhaCungCapForm : Form
    {
        public NhaCungCapForm()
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
        bool dangChinhSua = false;

        private NhanVien currentUser;

        public NhaCungCapForm(NhanVien user)
        {
            InitializeComponent();

            currentUser = user;
            this.Load += NhaCungCapForm_Load;

        }
        void BatTatChucNang(bool giatri)
        {
            dangChinhSua = giatri;

            txtNhaCungCapID.Enabled = giatri;
            txtTenNhaCungCap.Enabled = giatri;
            txtSoDienThoai.Enabled = giatri;
            txtDiaChi.Enabled = giatri;
            txtEmail.Enabled = giatri;
            txtGhiChu.Enabled = giatri;
            pcbLuu.BackColor = giatri ? Color.Transparent : Color.Gray;

        }
        private void pcbThem_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbThem);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }
            string TaoMaNCC()
            {
                var last = context.NhaCungCaps
                    .OrderByDescending(x => x.Id)
                    .FirstOrDefault();

                if (last == null)
                    return "NCC001";

                int number = last.Id + 1;

                return "NCC" + number.ToString("D3");
            }
            xuLyThem = true;
            BatTatChucNang(true);

            txtNhaCungCapID.Text = TaoMaNCC();
            txtTenNhaCungCap.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();

            txtNhaCungCapID.Focus();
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

            if (dgvNhaCungCap.CurrentRow == null)
            {
                MessageBox.Show("Chưa chọn dòng!");
                return;
            }

            int id = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells[0].Value);

            var ncc = context.NhaCungCaps.FirstOrDefault(x => x.Id == id);

            if (ncc != null)
            {
                context.NhaCungCaps.Remove(ncc);
                context.SaveChanges();

                LoadData();

                MessageBox.Show("Xóa thành công!");
            }
            else
            {
                MessageBox.Show("Không tìm thấy!");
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
            if (dgvNhaCungCap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn dòng!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dgvNhaCungCap.CurrentRow.Cells[0].Value);
        }

        private void pcbLuu_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbLuu);
            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            string sdt = txtSoDienThoai.Text.Trim();

            if (string.IsNullOrWhiteSpace(txtTenNhaCungCap.Text))
                MessageBox.Show("Nhập tên NCC");
            else if (string.IsNullOrWhiteSpace(txtEmail.Text))
                MessageBox.Show("Nhập Email");
            else if (sdt.Length != 10 || !sdt.All(char.IsDigit))
                MessageBox.Show("SĐT sai");
            else
            {
                if (xuLyThem)
                {
                    var ncc = new NhaCungCap
                    {
                        Id = context.NhaCungCaps.Any()
                            ? context.NhaCungCaps.Max(x => x.Id) + 1
                            : 1,

                        TenNhaCungCap = txtTenNhaCungCap.Text,
                        SoDienThoai = sdt,
                        DiaChi = txtDiaChi.Text,
                        Email = txtEmail.Text,
                        GhiChu = txtGhiChu.Text
                    };

                    context.NhaCungCaps.Add(ncc);
                }
                else
                {
                    var ncc = context.NhaCungCaps.Find(id);
                    if (ncc != null)
                    {
                        ncc.TenNhaCungCap = txtTenNhaCungCap.Text;
                        ncc.SoDienThoai = sdt;
                        ncc.DiaChi = txtDiaChi.Text;
                        ncc.Email = txtEmail.Text;
                        ncc.GhiChu = txtGhiChu.Text;
                    }
                }

                context.SaveChanges();
                LoadData();
                BatTatChucNang(false);
                MessageBox.Show("Lưu thành công!");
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
            var query = context.NhaCungCaps.AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtNhaCungCapID.Text))
                query = query.Where(x => x.TenNhaCungCap.Contains(txtNhaCungCapID.Text));

            if (!string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
                query = query.Where(x => x.SoDienThoai.Contains(txtSoDienThoai.Text));

            var kq = query.ToList();

            if (kq.Count > 0)
                dgvNhaCungCap.DataSource = kq;
            else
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
                                NhaCungCap ncc = new NhaCungCap();
                                ncc.TenNhaCungCap = r["TenNhaCungCap"].ToString();
                                ncc.SoDienThoai = r["SoDienThoai"].ToString();
                                ncc.DiaChi = r["DiaChi"].ToString();
                                ncc.Email = r["Email"].ToString();
                                ncc.GhiChu = r["GhiChu"].ToString();

                                context.NhaCungCaps.Add(ncc);
                            }
                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " dòng", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            NhaCungCapForm_Load(sender, e);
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

        private void pcbXuat_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbXuat);
            SaveFileDialog saveFileDiaLog = new SaveFileDialog();
            saveFileDiaLog.Title = "Xuất dữ liệu Nhà Cung Cấp";
            saveFileDiaLog.Filter = "Tập tin Excel|*.xlsx";

            if (saveFileDiaLog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    table.Columns.AddRange(new DataColumn[6]{
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenNhaCungCap", typeof(string)),
                new DataColumn("SoDienThoai", typeof(string)),
                new DataColumn("DiaChi", typeof(string)),
                new DataColumn("Email", typeof(string)),
                new DataColumn("GhiChu", typeof(string))
            });

                    var dsNCC = context.NhaCungCaps.ToList();

                    if (dsNCC != null)
                    {
                        foreach (var p in dsNCC)
                        {
                            table.Rows.Add(
                                p.Id,
                                p.TenNhaCungCap,
                                p.SoDienThoai,
                                p.DiaChi,
                                p.Email,
                                p.GhiChu
                            );
                        }
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "NhaCungCap");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDiaLog.FileName);

                        MessageBox.Show("Xuất Excel thành công!",
                            "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }
        void LoadData()
        {
            bs.DataSource = context.NhaCungCaps.ToList();

            dgvNhaCungCap.DataSource = bs;


            
        }
        private BindingSource bs = new BindingSource();
        private void NhaCungCapForm_Load(object sender, EventArgs e)
        {

            if (!AuthHelper.IsAdmin())
            {
                MessageBox.Show("Không có quyền!");
                return;
            }

            dgvNhaCungCap.AutoGenerateColumns = false;

            LoadData();

            dgvNhaCungCap.Columns.Clear();

            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Id",
                DataPropertyName = "Id",
                HeaderText = "Mã NCC"
            });

            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "TenNhaCungCap",
                DataPropertyName = "TenNhaCungCap",
                HeaderText = "Tên nhà cung cấp"
            });

            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "SoDienThoai",
                DataPropertyName = "SoDienThoai",
                HeaderText = "Số điện thoại"
            });

            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "DiaChi",
                DataPropertyName = "DiaChi",
                HeaderText = "Địa chỉ"
            });

            dgvNhaCungCap.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "Email",
                DataPropertyName = "Email",
                HeaderText = "Email"
            });
            dgvNhaCungCap.Columns.AddRange(new DataGridViewTextBoxColumn()
            {
                Name = "GhiChu",
                DataPropertyName = "GhiChu",
                HeaderText = "Ghi chú"
            });

            dgvNhaCungCap.BorderStyle = BorderStyle.None;
            dgvNhaCungCap.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
            dgvNhaCungCap.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215);
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 43, 54);
            dgvNhaCungCap.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNhaCungCap.EnableHeadersVisualStyles = false;
            dgvNhaCungCap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNhaCungCap.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgvNhaCungCap.GridColor = Color.LightGray;
            BatTatChucNang(false);
            

            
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

        private void pcbHuyBo_Click(object sender, EventArgs e)
        {
            ActiveIcon(pcbHuyBo);
            NhaCungCapForm_Load(sender, e);
            txtTenNhaCungCap.Clear();
            txtSoDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtGhiChu.Clear();
        }
    }
}
