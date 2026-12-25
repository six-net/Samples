using Sixnet.Development.Data;
using Sixnet.Development.Domain.Model;
using Sixnet.Development.Domain.Service;
using Sixnet.Development.Events;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Events.Sys.Permissions;

namespace SixnetTest.Module.Domain.Sys.Service.Permissions.Command
{
    /// <summary>
    /// 权限业务服务
    /// </summary>
    public class PermissionCommandService : SixnetBaseCommandService<Permission>, IPermissionCommandService
    {
        #region 保存权限

        /// <summary>
        /// 保存前
        /// </summary>
        /// <param name="context"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataBeforeAsync(SixnetSaveDataContext<Permission> context, Action<SixnetDataOperationOptions> configure = null)
        {
            if (context.IsUpdate)
            {
                await SixnetEventBus.PublishAsync(new PermissionUpdatingEvent()
                {
                    PermissionIds = [context.OldData.Id]
                }).ConfigureAwait(false);
            }
        }

        #endregion


        #region 禁用指定分组下的权限

        /// <summary>
        /// 禁用指定分组下的权限
        /// </summary>
        /// <param name="permissionGroupIds">权限分组编号</param>
        /// <returns></returns>
        public async Task DisablePermissionByGroupAsync(IEnumerable<long> permissionGroupIds)
        {
            if (permissionGroupIds.IsNullOrEmpty())
            {
                return;
            }
            var permissionIds = await repository
                .AsQueryable(p => permissionGroupIds.Contains(p.PermissionGroupId))
                .SelectAsSource(p => p.Id)
                .ToListAsync();
            await SixnetEventBus.PublishAsync(new PermissionUpdatingEvent()
            {
                PermissionIds = permissionIds
            });
            await repository.UpdateAsync(p => p.Status == PermissionStatus.Disable, p => permissionGroupIds.Contains(p.PermissionGroupId)).ConfigureAwait(false);
        }

        #endregion

        #region 启用指定分组下的权限

        /// <summary>
        /// 启用指定分组下的权限
        /// </summary>
        /// <param name="permissionGroupIds">权限分组编号</param>
        /// <returns></returns>
        public async Task EnablePermissionByGroupAsync(IEnumerable<long> permissionGroupIds)
        {
            if (permissionGroupIds.IsNullOrEmpty())
            {
                return;
            }
            var permissionIds = await repository
                .AsQueryable(p => permissionGroupIds.Contains(p.PermissionGroupId))
                .SelectAsSource(p => p.Id)
                .ToListAsync();
            await SixnetEventBus.PublishAsync(new PermissionUpdatingEvent()
            {
                PermissionIds = permissionIds
            });
            await repository.UpdateAsync(p => p.Status == PermissionStatus.Enable, p => permissionGroupIds.Contains(p.PermissionGroupId)).ConfigureAwait(false);
        }

        #endregion
    }
}