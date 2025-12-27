using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace BUS
{
    public class TK_BUS 
    {
        Tk_DAL dal = new Tk_DAL();
        public DataTable Load()
        {
            return dal.Load();
        }

        public bool DangNhap(TK_DTO tk)
        {
            return dal.DangNhap(tk).Rows.Count > 0;
        }
        public void Insert(TK_DTO tk)
        {
            // Có thể kiểm tra dữ liệu ở đây
            if (tk.TenDangNhap == "")
                throw new Exception("Tên đăng nhập không để trống ");
                dal.Insert(tk);
        }

        public void Update(TK_DTO tk)
        {
            dal.Update(tk);
        }
        public void Delete(string tenDangNhap)
        {
            dal.Delete(tenDangNhap);
        }
    }
}
