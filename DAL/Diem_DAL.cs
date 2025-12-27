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
    public class Diem_DAL : Connect
    {
        public DataTable Load()
        {
            return LoadData(@"SELECT ID, ID_SinhVien, ID_MonHoc, Diem, IDLanThi
                              FROM Diem");
        }

        public void Insert(Diem_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"INSERT INTO Diem
                                                     (ID_SinhVien, ID_MonHoc, Diem, IDLanThi)
                                              VALUES (@ID_SV, @ID_MH, @Diem, @ID_LanThi)");
            cmd.Parameters.AddWithValue("@ID_SV", ob.ID_SinhVien);
            cmd.Parameters.AddWithValue("@ID_MH", ob.ID_MonHoc);
            cmd.Parameters.AddWithValue("@Diem", ob.Diem);
            cmd.Parameters.AddWithValue("@ID_LanThi", ob.IDLanThi);
            ExcuteNonQuery(cmd);
        }

        public void Update(Diem_DTO ob)
        {
            SqlCommand cmd = new SqlCommand(@"UPDATE Diem
                                              SET    ID_SinhVien = @ID_SV,
                                                     ID_MonHoc   = @ID_MH,
                                                     Diem        = @Diem,
                                                     IDLanThi    = @ID_LanThi
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@ID_SV", ob.ID_SinhVien);
            cmd.Parameters.AddWithValue("@ID_MH", ob.ID_MonHoc);
            cmd.Parameters.AddWithValue("@Diem", ob.Diem);
            cmd.Parameters.AddWithValue("@ID_LanThi", ob.IDLanThi);
            cmd.Parameters.AddWithValue("@Original_ID", ob.ID);
            ExcuteNonQuery(cmd);
        }

        public void Delete(int id)
        {
            SqlCommand cmd = new SqlCommand(@"DELETE FROM Diem
                                              WHERE  (ID = @Original_ID)");
            cmd.Parameters.AddWithValue("@Original_ID", id);
            ExcuteNonQuery(cmd);
        }
    }
}

