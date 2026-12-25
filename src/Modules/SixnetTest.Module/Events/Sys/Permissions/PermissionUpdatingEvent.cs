using Sixnet.Development.Events;

namespace SixnetTest.Module.Events.Sys.Permissions
{
    /// <summary>
    /// 权限更新事件
    /// </summary>
    public class PermissionUpdatingEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 权限编号
        /// </summary>
        public List<long> PermissionIds { get; set; }
    }
}
