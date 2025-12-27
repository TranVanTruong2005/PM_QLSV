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
    public class LanThi_BUS
    {
        LanThi_DAL dal = new LanThi_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }

        public void Insert(LanThi_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(LanThi_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

