using Sixnet.Development.Events;

namespace SixnetTest.Module.Events.Sys.UserRoles
{
    /// <summary>
    /// 用户的角色变更事件
    /// </summary>
    public class UserRoleChangedEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public List<long> UserIds { get; set; }
    }
}
