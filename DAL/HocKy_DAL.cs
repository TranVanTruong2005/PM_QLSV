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
    public class HocKy_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, TenHocKy, ID_NganhHoc
                              FROM HocKy");
        }
        public DataTable Load(int id)
        {
            SqlCommand cmd = new SqlCommand(@"SELECT ID, TenHocKy, ID_NganhHoc
                                              FROM HocKy
                                              WHERE ID_NganhHoc = @ID_NganhHoc");
        
            cmd.Parameters.AddWithValue("@ID_NganhHoc", id);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                cmd.Connection = conn;
                da.Fill(dt);
                return dt;
            }
        }

        public void Insert(HocKy_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO HocKy
                                                     (TenHocKy, ID_NganhHoc)
                                              VALUES (@TenHocKy, @ID_NganhHoc)");
            cmd.Parameters.AddWithValue("@TenHocKy", ob.TenHocKy);
            cmd.Parameters.AddWithValue("@ID_NganhHoc", ob.ID_NganhHoc);
            ExcuteNonQuery(cmd);
        }

        public void Update(HocKy_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE HocKy
                                              SET    TenHocKy    = @TenHocKy,
                                                     ID_NganhHoc = @ID_NganhHoc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@TenHocKy", ob.TenHocKy);
            cmd.Parameters.AddWithValue("@ID_NganhHoc", ob.ID_NganhHoc);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM HocKy
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}

