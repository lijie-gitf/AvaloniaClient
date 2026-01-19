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
        public ITenant itenant = null;//多租户事务、GetConnection、IsAnyConnection等功能
        public Repository(ISqlSugarClient db=null)//如果要切换仓储，db要改为null
        {
            itenant = db.AsTenant();//用来处理事务
            base.Context = db.AsTenant().GetConnectionWithAttr<T>();//获取子Db
        }
    }
}
