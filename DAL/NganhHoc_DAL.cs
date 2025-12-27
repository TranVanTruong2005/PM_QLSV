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
    public class NganhHoc_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, TenNganhHoc, ID_Khoa
                              FROM NganhHoc");
        }
        public DataTable Load(int id)
        {
            SqlCommand cmd = new SqlCommand(@"SELECT ID, TenNganhHoc, ID_Khoa
                              FROM NganhHoc
                              WHERE (ID_Khoa = @ID_Khoa)");
            cmd.Parameters.AddWithValue("@ID_Khoa", id);
            using(SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                cmd.Connection = conn;
                da.Fill(dt);
                return dt;
            }    
        }

        public void Insert(NganhHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO NganhHoc
                                                     (TenNganhHoc, ID_Khoa)
                                              VALUES (@TenNganhHoc, @ID_Khoa)");
            cmd.Parameters.AddWithValue("@TenNganhHoc", ob.TenNganhHoc);
            cmd.Parameters.AddWithValue("@ID_Khoa", ob.ID_Khoa);
            ExcuteNonQuery(cmd);
        }

        public void Update(NganhHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE NganhHoc
                                              SET    TenNganhHoc = @TenNganhHoc,
                                                     ID_Khoa      = @ID_Khoa
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@TenNganhHoc", ob.TenNganhHoc);
            cmd.Parameters.AddWithValue("@ID_Khoa", ob.ID_Khoa);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM NganhHoc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}

