using Sixnet.Development.Events;

namespace SixnetTest.Module.Events.Sys.Roles
{
    /// <summary>
    /// 删除角色前事件
    /// </summary>
    public class RoleDeletingEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public IEnumerable<long> RoleIds { get; set; }
    }
}
