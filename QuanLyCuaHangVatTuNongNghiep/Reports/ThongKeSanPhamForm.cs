using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangVatTuNongNghiep.Data; // Gọi namespace chứa các Models (SanPham, LoaiSanPham...)

namespace QuanLyCuaHangVatTuNongNghiep.Reports
{
    public partial class ThongKeSanPhamForm : Form
    {
        // 1. Khởi tạo DbContext (Thay 'MyDbContext' bằng tên class DbContext thực tế của bạn)
        QuanLyVatTuContext context = new QuanLyVatTuContext();

        // 2. Khởi tạo DataTable từ file DataSet (.xsd) bạn đã tạo
        // (Giả sử file DataSet tên là SanPhamDataSet và DataTable bạn đặt tên là DanhSachSanPham)
        QLCHVTNNDataSet.DanhSachSanPhamDataTable danhSachSanPhamDataTable = new QLCHVTNNDataSet.DanhSachSanPhamDataTable();

        // 3. Đường dẫn tới file Report. Nếu dùng .NET 6/7/8, hãy điều chỉnh "net5.0-windows" cho đúng phiên bản.
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net5.0-windows", "Reports");

        public ThongKeSanPhamForm()
        {
            InitializeComponent();
        }

        private void ThongKeSanPhamForm_Load(object sender, EventArgs e)
        {
            // BƯỚC 1: Truy vấn dữ liệu từ Entity Framework
            // Dùng Select để bóc tách chính xác các cột cần thiết cho báo cáo
            var danhSachSanPham = context.SanPhams.Select(r => new
            {
                colId = r.colId,
                TenSanPham = r.TenSanPham,
                LoaiSanPhamID = r.LoaiSanPhamID,
                DonViTinh = r.DonViTinh,
                GiaNhap = r.GiaNhap,
                GiaBan = r.GiaBan,
                GiaBanLe = r.GiaBanLe,
                GiaBanSi = r.GiaBanSi,
                HanSuDung = r.HanSuDung,
                HinhAnh = r.HinhAnh,
                NhaCungCapID = r.NhaCungCapID,
                SoLuongTon = r.SoLuongTon
            }).ToList();

            // BƯỚC 2: Đổ dữ liệu vào DataTable
            danhSachSanPhamDataTable.Clear();
            foreach (var row in danhSachSanPham)
            {
                // Gọi hàm Add...Row được tự động sinh ra trong DataSet
                // Lưu ý: Thứ tự truyền biến vào phải khớp với thứ tự cột bạn đã thiết kế
                danhSachSanPhamDataTable.AddDanhSachSanPhamRow(
                    row.colId,
                    row.TenSanPham,
                    row.LoaiSanPhamID,
                    row.DonViTinh,
                    row.GiaNhap,
                    row.GiaBan,
                    row.GiaBanLe,
                    row.GiaBanSi,
                    row.HanSuDung,
                    row.HinhAnh ?? "", // Xử lý nếu HinhAnh bị null để tránh lỗi DataTable
                    row.NhaCungCapID,
                    row.SoLuongTon
                );
            }

            // BƯỚC 3: Cấu hình Data Source cho Report Viewer
            ReportDataSource reportDataSource = new ReportDataSource();
            // Tên "DanhSachSanPham" ở đây PHẢI KHỚP TUYỆT ĐỐI với tên Dataset (Data Source Name) bạn đặt bên trong file RDLC
            reportDataSource.Name = "DanhSachSanPham";
            reportDataSource.Value = danhSachSanPhamDataTable;

            // BƯỚC 4: Nạp dữ liệu và hiển thị lên UI
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(reportDataSource);

            // Thay "rptThongKeSanPham.rdlc" bằng tên file báo cáo của bạn
            reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptThongKeSanPham.rdlc");

            // Thiết lập chế độ xem mặc định (In theo khổ giấy) và tỷ lệ zoom
            reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            reportViewer1.ZoomMode = ZoomMode.Percent;
            reportViewer1.ZoomPercent = 100;

            // Làm mới báo cáo để render dữ liệu
            reportViewer1.RefreshReport();
        }
    }
}