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
    public class HinhThuc_BUS
    {
        HinhThuc_DAL dal = new HinhThuc_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }

        public DataTable Load(int id)
        {
            return dal.Load(id);
        }

        public void Insert(HinhThuc_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(HinhThuc_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

