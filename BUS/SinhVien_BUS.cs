using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class SinhVien_BUS
    {
        SinhVien_DAL dal = new SinhVien_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }
        public DataTable Load(int idLop)
        {
            return dal.Load_byLop(idLop);
        }


        public void Insert(SinhVien_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(SinhVien_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

