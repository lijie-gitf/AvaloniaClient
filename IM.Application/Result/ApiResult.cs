using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IM.Application.Result
{
    /// <summary>
    /// 接口返回公共类
    /// </summary>
    public class ApiResult
    {
        /// <summary>
        /// 返回代码
        /// </summary>
        public int Code { get; set; }


        /// <summary>
        /// 返回消息
        /// </summary>
        public string Message { get; set; }
    }

    public class ApiResult<T> : ApiResult
    {
        public T? Data { get; set; }
    }
}
