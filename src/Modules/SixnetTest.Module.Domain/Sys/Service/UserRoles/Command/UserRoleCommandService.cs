using Sixnet.DependencyInjection;
using Sixnet.Development.Events;
using Sixnet.Development.Repository;
using Sixnet.Exceptions;
using Sixnet.Model.Paging;
using SixnetTest.Enumerations;
using SixnetTest.Module.Domain.Sys.UserRoles;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Events.Sys.Roles;
using SixnetTest.Module.Events.Sys.RolePermissions;
using SixnetTest.Module.Events.Sys.UserRoles;
using Sixnet;

namespace SixnetTest.Module.Domain.Sys.Service.UserRoles.Command
{
    /// <summary>
    /// 用户角色业务服务
    /// </summary>
    public class UserRoleCommandService(ISixnetRepository<UserRole> repository) : IUserRoleCommandService
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignUserForRoleParameter parameter)
        {
            SixnetThrower.ThrowArgNullIf((parameter?.RoleId ?? 0) < 1, "未指定要分配权限的角色编号");
            var fullCover = parameter.ChangeMethod == RelationDataChangeMethod.FullCover;
            SixnetThrower.ThrowNotSupportIf(parameter.UserIds.IsNullOrEmpty() && !fullCover, "未指定任何要分配的用户");

            var userIds = parameter.UserIds;
            if (fullCover)
            {
                userIds = (await repository.GetListAsync(ur => ur.RoleId == parameter.RoleId).ConfigureAwait(false))
                    .Select(rp => rp.UserId).ToList();
            }
            // 移除当前数据
            await repository.AsQueryable()
                .Where(pa => pa.RoleId == parameter.RoleId)
                .WhereIf(!fullCover, pa => parameter.UserIds.Contains(pa.UserId))
                .DeleteAsync();
            // 添加新的数据
            if (!parameter.UserIds.IsNullOrEmpty())
            {
                var newRolePermissions = parameter.UserIds.Select(p => new UserRole()
                {
                    UserId = p,
                    RoleId = parameter.RoleId
                });
                await repository.AddAsync(newRolePermissions);
            }
            // 发布用户角色变更事件
            if (!userIds.IsNullOrEmpty())
            {
                await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
                {
                    UserIds = userIds
                }).ConfigureAwait(false);
            }
        }

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignRoleForUserParameter parameter)
        {
            SixnetThrower.ThrowArgNullIf((parameter?.UserId ?? 0) < 1, "未指定要分配角色的用户编号");
            var fullCover = parameter.ChangeMethod == RelationDataChangeMethod.FullCover;
            SixnetThrower.ThrowNotSupportIf(parameter.RoleIds.IsNullOrEmpty() && !fullCover, "未指定任何要分配的角色数据");

            // 移除当前数据
            await repository.AsQueryable()
                .Where(rp => rp.UserId == parameter.UserId)
                .WhereIf(!fullCover, rp => parameter.RoleIds.Contains(rp.RoleId))
                .DeleteAsync();
            // 添加新的数据
            if (!parameter.RoleIds.IsNullOrEmpty())
            {
                var newRolePermissions = parameter.RoleIds.Select(a => new UserRole()
                {
                    UserId = parameter.UserId,
                    RoleId = a
                });
                await repository.AddAsync(newRolePermissions);
            }
            // 发布用户角色变更事件
            await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
            {
                UserIds = [parameter.UserId]
            }).ConfigureAwait(false);
        }

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="userRoles">要解除用户&角色分配</param>
        /// <returns></returns>
        public async Task UnassignAsync(IEnumerable<UserRole> userRoles)
        {
            if (userRoles.IsNullOrEmpty())
            {
                return;
            }

            var delNum = await repository.DeleteAsync(userRoles).ConfigureAwait(false);
            SixnetThrower.ThrowDeleteFailedIf<UserRole>(delNum < 1);

            // 发布用户角色变更事件
            await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
            {
                UserIds = userRoles.Select(c => c.UserId).Distinct().ToList()
            }).ConfigureAwait(false);
        }

        #endregion

        #region 监听处理角色更新事件

        /// <summary>
        /// 监听处理角色更新事件
        /// </summary>
        /// <param name="roleUpdatedEvent"></param>
        /// <returns></returns>
        public async Task HandleRoleUpdatedEventAsync(RoleUpdatedEvent roleUpdatedEvent)
        {
            var newRole = roleUpdatedEvent?.NewRole;
            var oldRole = roleUpdatedEvent?.OldRole;
            if (newRole == null || oldRole == null || newRole.Status == oldRole.Status)
            {
                return;
            }

            // 获取角色对应的用户
            var userRoleRepository = SixnetApp.GetRepository<UserRole>();
            var page = 1;
            SixnetPagingInfo<UserRole> userRolePaging = null;
            do
            {
                userRolePaging = await userRoleRepository.AsQueryable()
                .Where(ur => ur.RoleId == newRole.Id)
                .Select(ur => ur.UserId)
                .Distinct()
                .OrderBy(ur => ur.UserId)
                .ToPagingAsync(page++, 100).ConfigureAwait(false);

                var userIds = userRolePaging.Items?.Select(c => c.UserId).ToList();
                if (!userIds.IsNullOrEmpty())
                {
                    await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
                    {
                        UserIds = userIds
                    });
                }
            } while (userRolePaging != null && userRolePaging.PageCount > userRolePaging.Page);
        }

        #endregion

        #region 监听处理删除角色事件

        /// <summary>
        /// 监听处理删除角色事件
        /// </summary>
        /// <param name="roleDeletingEvent"></param>
        /// <returns></returns>
        public async Task HandleRoleDeletingEventAsync(RoleDeletingEvent roleDeletingEvent)
        {
            var roleIds = roleDeletingEvent?.RoleIds;
            if (roleIds.IsNullOrEmpty())
            {
                return;
            }
            // 获取角色对应的用户
            var userRoleRepository = SixnetApp.GetRepository<UserRole>();
            var page = 1;
            SixnetPagingInfo<UserRole> userRolePaging = null;
            do
            {
                userRolePaging = await userRoleRepository.AsQueryable()
                .Where(ur => roleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId)
                .Distinct()
                .OrderBy(ur => ur.UserId)
                .ToPagingAsync(page++, 100).ConfigureAwait(false);

                var userIds = userRolePaging.Items?.Select(c => c.UserId).ToList();
                if (!userIds.IsNullOrEmpty())
                {
                    await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
                    {
                        UserIds = userIds
                    });
                }
            } while (userRolePaging != null && userRolePaging.PageCount > userRolePaging.Page);
        }

        #endregion

        #region 监听处理角色权限变更事件

        /// <summary>
        /// 监听处理角色权限变更事件
        /// </summary>
        /// <param name="rolePermissionChangedEvent"></param>
        /// <returns></returns>
        public async Task HandleRolePermissionChangedEventAsync(RolePermissionChangedEvent rolePermissionChangedEvent)
        {
            var roleIds = rolePermissionChangedEvent.RoleIds;
            if (roleIds.IsNullOrEmpty())
            {
                return;
            }
            // 获取角色对应的用户
            var userRoleRepository = SixnetApp.GetRepository<UserRole>();
            var page = 1;
            SixnetPagingInfo<UserRole> userRolePaging = null;
            do
            {
                userRolePaging = await userRoleRepository.AsQueryable()
                .Where(ur => roleIds.Contains(ur.RoleId))
                .Select(ur => ur.UserId)
                .Distinct()
                .OrderBy(ur => ur.UserId)
                .ToPagingAsync(page++, 100).ConfigureAwait(false);

                var userIds = userRolePaging.Items?.Select(c => c.UserId).ToList();
                if (!userIds.IsNullOrEmpty())
                {
                    await SixnetEventBus.PublishAsync(new UserRoleChangedEvent()
                    {
                        UserIds = userIds
                    });
                }
            } while (userRolePaging != null && userRolePaging.PageCount > userRolePaging.Page);
        }

        #endregion
    }
}