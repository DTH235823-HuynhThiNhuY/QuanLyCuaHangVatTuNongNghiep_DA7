using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public static class AuthHelper
    {
        public static NhanVien CurrentUser { get; set; }

        public static bool IsAdmin()
        {
            return CurrentUser != null && CurrentUser.QuyenHan;
        }
    }
}
