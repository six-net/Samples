using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SixnetTest.Models
{
    /// <summary>
    /// 数据详情返回结果
    /// </summary>
    public class DataDetailResult<T>
    {
        /// <summary>
        /// 配置信息
        /// </summary>
        public object Options { get; set; }

        /// <summary>
        /// 数据对象
        /// </summary>
        public T Data { get; set; }
    }
}
