using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sixnet.Development.Events;

namespace SixnetTest.Module.Events.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限变更时间
    /// </summary>
    public class RolePermissionChangedEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }
    }
}
