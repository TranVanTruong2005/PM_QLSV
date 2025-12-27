using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class Tk_DAL:Connect
    {
        Connect db = new Connect();
        public DataTable Load()
        {
            string sql = "SELECT * FROM TaiKhoan";
            return db.LoadData(sql);
        }
        public DataTable DangNhap(TK_DTO tk)
        {
            string sql = $"SELECT * FROM TaiKhoan " +
                         $"WHERE TenDangNhap = N'{tk.TenDangNhap}' " +
                         $"AND MatKhau = N'{tk.MatKhau}'";
            return db.LoadData(sql);
        }
        public void Insert(TK_DTO tk)
        {
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO TaiKhoan VALUES (@Ten, @MK, @Quyen, @GC)");

            cmd.Parameters.AddWithValue("@Ten", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MK", tk.MatKhau);
            cmd.Parameters.AddWithValue("@Quyen", tk.Quyen);
            db.ExcuteNonQuery(cmd);
        }
        public void Update(TK_DTO tk)
        {
            SqlCommand cmd = new SqlCommand( 
                "UPDATE TaiKhoan SET MatKhau=@MK, Quyen=@Q WHERE TenDangNhap=@Ten");

            cmd.Parameters.AddWithValue("@Ten", tk.TenDangNhap);
            cmd.Parameters.AddWithValue("@MK", tk.MatKhau);
            cmd.Parameters.AddWithValue("@Q", tk.Quyen);
            db.ExcuteNonQuery(cmd);
        }
        public void Delete(string tenDangNhap)
        {
            SqlCommand cmd = new SqlCommand("DELETE FROM TaiKhoan WHERE TenDangNhap=@Ten");

            cmd.Parameters.AddWithValue("@Ten", tenDangNhap);
            db.ExcuteNonQuery(cmd);
        }
    }
}
