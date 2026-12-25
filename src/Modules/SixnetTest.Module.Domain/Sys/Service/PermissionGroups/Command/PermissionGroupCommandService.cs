using Sixnet.Development.Data;
using Sixnet.Development.Domain.Model;
using Sixnet.Development.Domain.Service;
using Sixnet.Development.Queryable;
using Sixnet.Exceptions;
using SixnetTest.Module.Domain.Sys.Service.Permissions.Command;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Command
{
    /// <summary>
    /// 权限分组业务服务
    /// </summary>
    public class PermissionGroupCommandService(IPermissionCommandService permissionCommandService)
        : SixnetBaseCommandService<PermissionGroup>, IPermissionGroupCommandService
    {
        #region 保存权限组

        /// <summary>
        /// 保存数据前
        /// </summary>
        /// <param name="context"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataBeforeAsync(SixnetSaveDataContext<PermissionGroup> context, Action<SixnetDataOperationOptions> configure = null)
        {
            var newData = context.NewData;
            var code = newData.Code;
            if (newData.ParentId < 1)
            {
                newData.FuncModuleCode = code;
            }
            else
            {
                var parentGroup = await repository.GetAsync(pg => pg.Id == newData.ParentId).ConfigureAwait(false);
                SixnetThrower.ThrowAppExceptionIf(parentGroup == null, "上级权限分组获取失败");
                newData.FuncModuleCode = parentGroup.FuncModuleCode;
            }
        }

        #endregion

        #region 禁用权限分组

        /// <summary>
        /// 禁用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        public async Task DisablePermissionGroupAsync(IEnumerable<long> groupIds)
        {
            if (groupIds.IsNullOrEmpty())
            {
                return;
            }

            // 获取下级所有分组编号
            var childGroupIds = await repository.AsQueryable()
                .Tree(pg => pg.Id, pg => pg.ParentId, SixnetTreeMatchingDirection.Down)
                .Where(pg => groupIds.Contains(pg.Id))
                .SelectAsSource(pg => pg.Id)
                .Distinct()
                .ToListAsync();

            // 禁用分组下的权限
            await permissionCommandService.DisablePermissionByGroupAsync(childGroupIds);
        }

        #endregion

        #region 启用权限分组

        /// <summary>
        /// 启用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        public async Task EnablePermissionGroupAsync(IEnumerable<long> groupIds)
        {
            if (groupIds.IsNullOrEmpty())
            {
                return;
            }

            // 获取下级所有分组编号
            var childGroupIds = await repository.AsQueryable()
                .Tree(pg => pg.Id, pg => pg.ParentId, SixnetTreeMatchingDirection.Down)
                .Where(pg => groupIds.Contains(pg.Id))
                .SelectAsSource(pg => pg.Id)
                .Distinct()
                .ToListAsync();

            // 启用分组下的权限
            await permissionCommandService.EnablePermissionByGroupAsync(childGroupIds);
        }

        #endregion
    }
}