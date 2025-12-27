using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;
using System.Data;

namespace BUS
{
    public class NganhHoc_BUS
    {
        NganhHoc_DAL dal = new NganhHoc_DAL();
        public DataTable Load()
        {
            return dal.Load();
        }
        public DataTable Load(int id)
        {
            return dal.Load(id);
        }
        public void Insert(NganhHoc_DTO ob)
        {
            dal.Insert(ob);
        }
        public void Update(NganhHoc_DTO ob)
        {
            dal.Update(ob);
        }
        public void Delete(int id)
        {
            dal.Delete(id);
        }
    }
}
