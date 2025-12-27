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
    public class LopHoc_DAL:Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, TenLop, ID_Nganh
                                            FROM LopHoc");
        }
        public void Insert(LopHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO LopHoc
                                                     (TenLop, ID_Nganh)
                                              VALUES (@TenLop, @ID_Nganh)");
            cmd.Parameters.AddWithValue("@TenLop", ob.TenLop);
            cmd.Parameters.AddWithValue("@ID_Nganh", ob.ID_Nganh);
            ExcuteNonQuery(cmd);
        }
        public DataTable Load_byNganh(int id)
        {
            SqlCommand cmd = new SqlCommand(@"SELECT ID, TenLop, ID_Nganh
                                      FROM LopHoc
                                      WHERE ID_Nganh = @ID_Nganh");
            cmd.Parameters.AddWithValue("@ID_Nganh", id);

            using (SqlDataAdapter da = new SqlDataAdapter(cmd))
            {
                DataTable dt = new DataTable();
                cmd.Connection = conn;
                da.Fill(dt);
                return dt;
            }
        }

        public void Update(LopHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE LopHoc
                                              SET    TenLop = @TenLop, ID_Nganh = @ID_Nganh
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@TenLop", ob.TenLop);
            cmd.Parameters.AddWithValue("@ID_Nganh", ob.ID_Nganh);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }
        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM LopHoc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}
