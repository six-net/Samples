using Sixnet.Development.Events;
using Sixnet.MQ;
using Sixnet.Security.Permission;
using Sixnet.Session;
using Sixnet.Token.Jwt;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Events.Sys.UserRoles;
using SixnetTest.Module.Events.Sys.Users;

namespace SixnetTest.Module.Config.Sys.Permissions
{
    public class PermissionEventHandler
    {
        #region 处理UserRoleChangedEvent

        [SixnetEventHandler<UserRoleChangedEvent>(true, SixnetEventTriggerTime.WorkCompleted)]
        public async Task HandleUserRoleChangedEventAsync(UserRoleChangedEvent e)
        {
            //  用户所属的角色发生变更 -> 刷新用户的权限缓存
            var userIds = e?.UserIds;
            if (!userIds.IsNullOrEmpty())
            {
                await SixnetMQ.EnqueueAsync(new InitUserPermissionMessage() { UserIds = userIds });
            }
        }

        #endregion

        #region 处理UserUpdatedEvent

        [SixnetEventHandler<UserUpdatedEvent>(true, SixnetEventTriggerTime.WorkCompleted)]
        public async Task HandleUserUpdatedEventAsync(UserUpdatedEvent e)
        {
            var newUser = e.NewUser;
            if (newUser != null && (newUser.Status != UserStatus.Running || newUser.IsArchived))
            {
                await SixnetJwtToken.DestroyAsync(new SixnetUserInfo()
                {
                    Id = newUser.Id.ToString(),
                });
                await SixnetPermissionManager.DeleteObjectPermissionAsync(PermissionObjectType.User, newUser.Id.ToString());
            }
        }

        #endregion

        #region 处理UserDeletedEvent

        [SixnetEventHandler<UserDeletedEvent>(true, SixnetEventTriggerTime.WorkCompleted)]
        public async Task HandleUserDeletedEventAsync(UserDeletedEvent e)
        {
            var userIds = e.UserIds;
            if (!userIds.IsNullOrEmpty())
            {
                foreach (var userId in userIds)
                {
                    await SixnetJwtToken.DestroyAsync(new SixnetUserInfo()
                    {
                        Id = userId.ToString(),
                    });
                    await SixnetPermissionManager.DeleteObjectPermissionAsync(PermissionObjectType.User, userId.ToString());
                }
            }
        }

        #endregion
    }
}
