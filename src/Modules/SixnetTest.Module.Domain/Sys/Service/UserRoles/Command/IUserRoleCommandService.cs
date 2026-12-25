using Sixnet.Development.Events;
using SixnetTest.Module.Domain.Sys.UserRoles;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Events.Sys.Roles;
using SixnetTest.Module.Events.Sys.RolePermissions;

namespace SixnetTest.Module.Domain.Sys.Service.UserRoles.Command
{
    /// <summary>
    /// 用户角色业务服务
    /// </summary>
    public interface IUserRoleCommandService
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignUserForRoleParameter parameter);

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignRoleForUserParameter parameter);

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="userRoles">要解除用户&角色分配</param>
        /// <returns></returns>
        Task UnassignAsync(IEnumerable<UserRole> userRoles);

        #endregion

        #region 监听处理角色更新事件

        /// <summary>
        /// 监听处理角色更新事件
        /// </summary>
        /// <param name="roleUpdatedEvent"></param>
        /// <returns></returns>
        [SixnetEventHandler<RoleUpdatedEvent>]
        Task HandleRoleUpdatedEventAsync(RoleUpdatedEvent roleUpdatedEvent);

        #endregion

        #region 监听处理删除角色事件

        /// <summary>
        /// 监听处理删除角色事件
        /// </summary>
        /// <param name="roleDeletingEvent"></param>
        /// <returns></returns>
        [SixnetEventHandler<RoleDeletingEvent>]
        Task HandleRoleDeletingEventAsync(RoleDeletingEvent roleDeletingEvent);

        #endregion

        #region 监听处理角色权限变更事件

        /// <summary>
        /// 监听处理角色权限变更事件
        /// </summary>
        /// <param name="rolePermissionChangedEvent"></param>
        /// <returns></returns>
        [SixnetEventHandler<RolePermissionChangedEvent>]
        Task HandleRolePermissionChangedEventAsync(RolePermissionChangedEvent rolePermissionChangedEvent);

        #endregion
    }
}