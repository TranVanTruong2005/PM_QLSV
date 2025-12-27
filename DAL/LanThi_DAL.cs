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
    public class LanThi_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, LanThi, NgayThi, MaMon
                              FROM LanThi");
        }

        public void Insert(LanThi_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO LanThi
                                                     (LanThi, NgayThi, MaMon)
                                              VALUES (@LanThi, @NgayThi, @MaMon)");
            cmd.Parameters.AddWithValue("@LanThi", ob.LanThi);
            cmd.Parameters.AddWithValue("@NgayThi", ob.NgayThi);
            cmd.Parameters.AddWithValue("@MaMon", ob.MaMon);
            ExcuteNonQuery(cmd);
        }

        public void Update(LanThi_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE LanThi
                                              SET    LanThi  = @LanThi,
                                                     NgayThi = @NgayThi,
                                                     MaMon   = @MaMon
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@LanThi", ob.LanThi);
            cmd.Parameters.AddWithValue("@NgayThi", ob.NgayThi);
            cmd.Parameters.AddWithValue("@MaMon", ob.MaMon);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM LanThi
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}

