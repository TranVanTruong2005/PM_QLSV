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
    public class HocKy_BUS
    {
        HocKy_DAL dal = new HocKy_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }
        public DataTable Load(int id)
        {
            return dal.Load(id);
        }

        public void Insert(HocKy_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(HocKy_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

