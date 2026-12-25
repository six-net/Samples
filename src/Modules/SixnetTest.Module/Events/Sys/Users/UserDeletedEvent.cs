using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sixnet.Development.Events;

namespace SixnetTest.Module.Events.Sys.Users
{
    /// <summary>
    /// 用户删除事件
    /// </summary>
    public class UserDeletedEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public IEnumerable<long> UserIds { get; set; }
    }
}
