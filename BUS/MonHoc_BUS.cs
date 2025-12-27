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
    public class MonHoc_BUS
    {
        MonHoc_DAL dal = new MonHoc_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }
        /*public DataTable Load(int id)
        {
            return dal.Load(id);
        }*/

        public void Insert(MonHoc_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(MonHoc_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

