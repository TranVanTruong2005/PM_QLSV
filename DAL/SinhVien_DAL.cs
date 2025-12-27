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
    public class SinhVien_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, MaSinhVien, TenSinhVien, NgaySinh, ID_Lop
                              FROM SinhVien");
        }
        public DataTable Load_byLop(int id)
        {
            SqlCommand cmd = new SqlCommand(@"SELECT ID, MaSinhVien, TenSinhVien, NgaySinh, ID_Lop
                                      FROM SinhVien
                                      WHERE ID_Lop = @ID_Lop");
            cmd.Parameters.AddWithValue("@ID_Lop", id);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                cmd.Connection = conn;
                da.Fill(dt);
                return dt;
            }
        }


        public void Insert(SinhVien_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO SinhVien
                                                     (MaSinhVien, TenSinhVien, NgaySinh, ID_Lop)
                                              VALUES (@MaSV, @TenSV, @NgaySinh, @ID_Lop)");
            cmd.Parameters.AddWithValue("@MaSV", ob.MaSinhVien);
            cmd.Parameters.AddWithValue("@TenSV", ob.TenSinhVien);
            cmd.Parameters.AddWithValue("@NgaySinh", ob.NgaySinh);
            cmd.Parameters.AddWithValue("@ID_Lop", ob.ID_Lop);
            ExcuteNonQuery(cmd);
        }

        public void Update(SinhVien_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE SinhVien
                                              SET    MaSinhVien = @MaSV,
                                                     TenSinhVien = @TenSV,
                                                     NgaySinh    = @NgaySinh,
                                                     ID_Lop      = @ID_Lop
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@MaSV", ob.MaSinhVien);
            cmd.Parameters.AddWithValue("@TenSV", ob.TenSinhVien);
            cmd.Parameters.AddWithValue("@NgaySinh", ob.NgaySinh);
            cmd.Parameters.AddWithValue("@ID_Lop", ob.ID_Lop);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM SinhVien
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}
