using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Sqlsugar.Abstract
{
    /// <summary>
    /// 领域模型实体接口
    /// </summary>
    public interface IEntity
    {
        /// <summary>
        /// 获取多个唯一标识
        /// </summary>
        /// <returns></returns>
        object[] GetKeys();
    }
    public interface IEntity<TKey> : IEntity
    {
        /// <summary>
        /// 获取唯一标识
        /// </summary>
        /// <returns></returns>
        TKey Id { get; }


    }
}
