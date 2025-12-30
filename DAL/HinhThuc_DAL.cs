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
    public class HinhThuc_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, HinhThuc, ID_HocKy
                              FROM HinhThuc");
        }
        public DataTable Load(int id)
        {
            SqlCommand cmd = new SqlCommand(@"SELECT ID, HinhThuc, ID_HocKy
                                              FROM HinhThuc
                                              WHERE ID_HocKy = @ID_HocKy");

            cmd.Parameters.AddWithValue("@ID_HocKy", id);
            cmd.Connection = conn;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }


        public void Insert(HinhThuc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO HinhThuc
                                                     (HinhThuc, ID_HocKy)
                                              VALUES (@HinhThuc, @ID_HocKy)");
            cmd.Parameters.AddWithValue("@HinhThuc", ob.HinhThuc);
            cmd.Parameters.AddWithValue("@ID_HocKy", ob.ID_HocKy);
            ExcuteNonQuery(cmd);
        }

        public void Update(HinhThuc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE HinhThuc
                                              SET    HinhThuc = @HinhThuc,
                                                     ID_HocKy = @ID_HocKy
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@HinhThuc", ob.HinhThuc);
            cmd.Parameters.AddWithValue("@ID_HocKy", ob.ID_HocKy);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM HinhThuc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}

