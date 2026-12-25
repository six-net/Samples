using Sixnet;
using Sixnet.MQ;
using Sixnet.Security.Permission;
using SixnetTest.Module.DTO.Sys.Permissions;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Service.Sys.Permissions;

namespace SixnetTest.Module.Config.Sys.Permissions
{
    /// <summary>
    /// 权限管理
    /// </summary>
    public static class PermissionManager
    {
        #region 初始化所有权限

        /// <summary>
        /// Init all permissions
        /// </summary>
        /// <returns></returns>
        public static void InitAllPermissions()
        {
            // Action permission
            SixnetMQ.Enqueue(new InitAllActionPermissionMessage());
        }

        #endregion

        #region 初始化用户权限

        /// <summary>
        /// 初始化用户权限
        /// </summary>
        /// <param name="userIds">用户编号</param>
        /// <returns></returns>
        public static async Task InitUserPermissionsAsync(List<long> userIds)
        {
            if (!userIds.IsNullOrEmpty())
            {
                foreach (var userId in userIds)
                {
                    await InitUserPermissionsAsync(userId);
                }
            }
        }

        /// <summary>
        /// 初始化用户权限缓存
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        public static async Task InitUserPermissionsAsync(long userId)
        {
            if (userId < 1)
            {
                return;
            }
            await SixnetPermissionManager.RefreshAuthenticatedUserPermissionAsync(userId.ToString()
                , async uid =>
                {
                    var permissionService = SixnetApp.GetInstance<IPermissionService>();
                    var userPermissions = await permissionService.GetPermissionsAsync(new PermissionFilterDto()
                    {
                        UserIds = [userId],
                        Status = PermissionStatus.Enable
                    }).ConfigureAwait(false);
                    return userPermissions?.Select(c => c.Id.ToString()).ToList();
                });
        }

        #endregion
    }
}
