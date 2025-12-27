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
    public class KhoaHoc_BUS
    {
        KhoaHoc_DAL dal = new KhoaHoc_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }

        public void Insert(KhoaHoc_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(KhoaHoc_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

