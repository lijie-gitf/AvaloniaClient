using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Sqlsugar.Db
{
    public class Repository<T>: SimpleClient<T> where T : class, new()
    {
        public Repository(ISqlSugarClient db=null)//如果要切换仓储，db要改为null
        {
            base.Context = db;
        }
    }
}
