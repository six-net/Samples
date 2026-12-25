using Sixnet.Development.Events;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Events.Sys.Users
{
    /// <summary>
    /// 用户更新事件
    /// </summary>
    public class UserUpdatedEvent : SixnetBaseEvent
    {
        /// <summary>
        /// 原始用户信息
        /// </summary>
        public User OldUser { get; set; }

        /// <summary>
        /// 新的用户信息
        /// </summary>
        public User NewUser { get; set; }
    }
}
