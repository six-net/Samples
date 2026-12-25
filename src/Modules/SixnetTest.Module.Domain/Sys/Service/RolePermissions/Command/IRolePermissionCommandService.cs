using Sixnet.Development.Events;
using SixnetTest.Module.Domain.Sys.RolePermissions;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Events.Sys.Permissions;

namespace SixnetTest.Module.Domain.Sys.Service.RolePermissions.Command
{
    /// <summary>
    /// 角色权限业务服务
    /// </summary>
    public interface IRolePermissionCommandService
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignPermissionForRoleParameter parameter);

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignRoleForPermissionParameter parameter);

        #endregion

        #region 解除角色&权限分配

        /// <summary>
        /// 解除角色&权限分配
        /// </summary>
        /// <param name="rolePermissions">角色权限</param>
        /// <returns></returns>
        Task UnassignAsync(IEnumerable<RolePermission> rolePermissions);

        #endregion

        #region 监听处理权限更新事件

        /// <summary>
        /// 监听处理权限更新事件
        /// </summary>
        /// <param name="permissionUpdatingEvent"></param>
        /// <returns></returns>
        [SixnetEventHandler<PermissionUpdatingEvent>]
        Task HandlePermissionUpdatingEventAsync(PermissionUpdatingEvent permissionUpdatingEvent);

        #endregion
    }
}