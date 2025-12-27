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
    public class KhoaHoc_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, TenKhoa
                              FROM KhoaHoc");
        }

        public void Insert(KhoaHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO KhoaHoc
                                                     (TenKhoa)
                                              VALUES (@TenKhoa)");
            cmd.Parameters.AddWithValue("@TenKhoa", ob.TenKhoa);
            ExcuteNonQuery(cmd);
        }

        public void Update(KhoaHoc_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE KhoaHoc
                                              SET    TenKhoa = @TenKhoa
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@TenKhoa", ob.TenKhoa);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM KhoaHoc
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}
