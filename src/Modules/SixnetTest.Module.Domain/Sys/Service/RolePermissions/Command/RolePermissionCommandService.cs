using Sixnet.Development.Events;
using Sixnet.Development.Repository;
using Sixnet.Exceptions;
using Sixnet.Model.Paging;
using SixnetTest.Enumerations;
using SixnetTest.Module.Domain.Sys.RolePermissions;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Events.Sys.Permissions;
using SixnetTest.Module.Events.Sys.RolePermissions;

namespace SixnetTest.Module.Domain.Sys.Service.RolePermissions.Command
{
    /// <summary>
    /// 角色权限业务服务
    /// </summary>
    public class RolePermissionCommandService(ISixnetRepository<RolePermission> repository) : IRolePermissionCommandService
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignPermissionForRoleParameter parameter)
        {
            SixnetThrower.ThrowArgNullIf((parameter?.RoleId ?? 0) < 1, "未指定要分配权限的角色编号");
            var fullCover = parameter.ChangeMethod == RelationDataChangeMethod.FullCover;
            SixnetThrower.ThrowNotSupportIf(parameter.PermissionIds.IsNullOrEmpty() && !fullCover, "未指定任何要分配的权限数据");

            // 移除当前数据
            await repository.AsQueryable()
                .Where(pa => pa.RoleId == parameter.RoleId)
                .WhereIf(!fullCover, pa => parameter.PermissionIds.Contains(pa.PermissionId))
                .DeleteAsync();

            // 添加新的数据
            if (!parameter.PermissionIds.IsNullOrEmpty())
            {
                var newRolePermissions = parameter.PermissionIds.Select(p => new RolePermission()
                {
                    PermissionId = p,
                    RoleId = parameter.RoleId
                });
                await repository.AddAsync(newRolePermissions);
            }

            // 发布角色权限变更事件
            await SixnetEventBus.PublishAsync(new RolePermissionChangedEvent()
            {
                RoleIds = [parameter.RoleId]
            }).ConfigureAwait(false);
        }

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignRoleForPermissionParameter parameter)
        {
            SixnetThrower.ThrowArgNullIf((parameter?.PermissionId ?? 0) < 1, "未指定要分配角色的权限编号");
            var fullCover = parameter.ChangeMethod == RelationDataChangeMethod.FullCover;
            SixnetThrower.ThrowNotSupportIf(parameter.RoleIds.IsNullOrEmpty() && !fullCover, "未指定任何要分配的角色数据");

            var roleIds = parameter.RoleIds;
            if (fullCover)
            {
                roleIds = (await repository.GetListAsync(rp => rp.PermissionId == parameter.PermissionId).ConfigureAwait(false))
                    .Select(rp => rp.RoleId).ToList();
            }
            // 移除当前数据
            await repository.AsQueryable()
                .Where(rp => rp.PermissionId == parameter.PermissionId)
                .WhereIf(!fullCover, rp => parameter.RoleIds.Contains(rp.RoleId))
                .DeleteAsync();

            // 添加新的数据
            if (!parameter.RoleIds.IsNullOrEmpty())
            {
                var newRolePermissions = parameter.RoleIds.Select(a => new RolePermission()
                {
                    PermissionId = parameter.PermissionId,
                    RoleId = a
                });
                await repository.AddAsync(newRolePermissions);
            }

            if (!roleIds.IsNullOrEmpty())
            {
                // 发布角色权限变更事件
                await SixnetEventBus.PublishAsync(new RolePermissionChangedEvent()
                {
                    RoleIds = roleIds
                }).ConfigureAwait(false);
            }
        }

        #endregion

        #region 解除角色&权限分配

        /// <summary>
        /// 解除角色&权限分配
        /// </summary>
        /// <param name="rolePermissions">角色权限</param>
        /// <returns></returns>
        public async Task UnassignAsync(IEnumerable<RolePermission> rolePermissions)
        {
            if (rolePermissions.IsNullOrEmpty())
            {
                return;
            }
            var delNum = await repository.DeleteAsync(rolePermissions).ConfigureAwait(false);
            SixnetThrower.ThrowDeleteFailedIf<RolePermission>(delNum < 1);

            // 发布角色权限变更事件
            await SixnetEventBus.PublishAsync(new RolePermissionChangedEvent()
            {
                RoleIds = rolePermissions.Select(c => c.RoleId).Distinct().ToList()
            }).ConfigureAwait(false);
        }

        #endregion

        #region 监听处理权限更新事件

        /// <summary>
        /// 监听处理权限更新事件
        /// </summary>
        /// <param name="permissionUpdatingEvent"></param>
        /// <returns></returns>
        public async Task HandlePermissionUpdatingEventAsync(PermissionUpdatingEvent permissionUpdatingEvent)
        {
            var permissionIds = permissionUpdatingEvent?.PermissionIds;
            if (permissionIds.IsNullOrEmpty())
            {
                return;
            }
            var page = 1;
            SixnetPagingInfo<RolePermission> rolePermissionPaging = null;
            do
            {
                rolePermissionPaging = await repository.AsQueryable(pa => permissionIds.Contains(pa.PermissionId))
                    .Select(pa => pa.RoleId)
                    .Distinct()
                    .ToPagingAsync(page++, 200);

                var roleIds = rolePermissionPaging.Items?.Select(c => c.RoleId).ToList();
                if (!roleIds.IsNullOrEmpty())
                {
                    await SixnetEventBus.PublishAsync(new RolePermissionChangedEvent()
                    {
                        RoleIds = roleIds
                    });
                }
            } while (rolePermissionPaging != null && rolePermissionPaging.PageCount > rolePermissionPaging.Page);
        }

        #endregion
    }
}