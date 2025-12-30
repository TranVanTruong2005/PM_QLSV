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
    public class MonHoc_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, MaMonHoc, TenMonHoc, SoGio, ID_HinhThuc
                              FROM MonHoc");
        }

        public DataTable Load(int id)
        {
            SqlCommand cmd = new SqlCommand( @"SELECT ID, MaMonHoc, TenMonHoc, SoGio, ID_HinhThuc
                                               FROM MonHoc
                                               WHERE ID_HinhThuc = @ID_HinhThuc");

            cmd.Parameters.AddWithValue("@ID_HinhThuc", id);
            cmd.Connection = conn;

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void Insert(MonHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO MonHoc
                                                     (MaMonHoc, TenMonHoc, SoGio, ID_HinhThuc)
                                              VALUES (@MaMon, @TenMon, @SoGio, @ID_HinhThuc)");
            cmd.Parameters.AddWithValue("@MaMon", ob.MaMonHoc);
            cmd.Parameters.AddWithValue("@TenMon", ob.TenMonHoc);
            cmd.Parameters.AddWithValue("@SoGio", ob.SoGio);
            cmd.Parameters.AddWithValue("@ID_HinhThuc", ob.ID_HinhThuc);
            ExcuteNonQuery(cmd);
        }

        public void Update(MonHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE MonHoc
                                              SET    MaMonHoc   = @MaMon,
                                                     TenMonHoc  = @TenMon,
                                                     SoGio      = @SoGio,
                                                     ID_HinhThuc = @ID_HinhThuc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@MaMon", ob.MaMonHoc);
            cmd.Parameters.AddWithValue("@TenMon", ob.TenMonHoc);
            cmd.Parameters.AddWithValue("@SoGio", ob.SoGio);
            cmd.Parameters.AddWithValue("@ID_HinhThuc", ob.ID_HinhThuc);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM MonHoc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}
