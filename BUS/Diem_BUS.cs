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
    public class Diem_BUS
    {
        Diem_DAL dal = new Diem_DAL();

        public DataTable Load()
        {
            return dal.Load();
        }

        public void Insert(Diem_DTO ob)
        {
            dal.Insert(ob);
        }

        public void Update(Diem_DTO ob)
        {
            dal.Update(ob);
        }

        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}

