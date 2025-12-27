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
    public class LopHoc_BUS
    {
        LopHoc_DAL dal = new LopHoc_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }
        public DataTable Load(int idNganh)
        {
            return dal.Load_byNganh(idNganh);
        }


        public void Insert(LopHoc_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(LopHoc_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

