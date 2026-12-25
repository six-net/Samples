using Sixnet.Development.Events;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Events.Sys.Roles
{
    /// <summary>
    /// 更新角色事件
    /// </summary>
    public class RoleUpdatedEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 原始角色信息
        /// </summary>
        public Role OldRole { get; set; }

        /// <summary>
        /// 新的角色信息
        /// </summary>
        public Role NewRole { get; set; }
    }
}
