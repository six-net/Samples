using Microsoft.VisualBasic;
using Sixnet.Development.Domain.Model;
using Sixnet.Development.Work;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.PermissionGroups;
using SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Command;
using SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Query;
using SixnetTest.Module.DTO.Sys.PermissionGroups;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Business.Sys.PermissionGroups
{
    /// <summary>
    /// 权限分组业务
    /// </summary>
    public class PermissionGroupBusiness(IPermissionGroupCommandService permissionGroupCommandService
        , IPermissionGroupQueryService permissionGroupQueryService) : IPermissionGroupBusiness
    {
        #region 获取权限分组

        /// <summary>
        /// 获取权限分组
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<PermissionGroupDto> GetPermissionGroupAsync(PermissionGroupFilterDto filterDto)
        {
            var permissionGroup = await permissionGroupQueryService.GetAsync(filterDto.MapTo<PermissionGroupFilter>()).ConfigureAwait(false);
            var permissionGroupDto = await permissionGroup.MapToAsync<PermissionGroupDto>(filterDto).ConfigureAwait(false);
            return permissionGroupDto;
        }

        /// <summary>
        /// 获取权限分组列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<List<PermissionGroupDto>> GetPermissionGroupsAsync(PermissionGroupFilterDto filterDto)
        {
            var permissionGroups = await permissionGroupQueryService.GetListAsync(filterDto.MapTo<PermissionGroupFilter>()).ConfigureAwait(false);
            var permissionGroupDtos = await permissionGroups.MapToAsync<List<PermissionGroupDto>>(filterDto).ConfigureAwait(false);
            return permissionGroupDtos;
        }

        #endregion

        #region 获取权限分组的级联数据结构

        /// <summary>
        /// 获取权限分组的级联数据结构
        /// </summary>
        /// <returns></returns>
        public Task<List<SixnetCascadingValue<long>>> GetPermissionGroupCascadeValuesAsync(PermissionGroupFilterDto filterDto)
        {
            return permissionGroupQueryService.GetPermissionGroupCascadeValuesAsync(filterDto.MapTo<PermissionGroupFilter>());
        }

        #endregion

        #region 保存权限分组

        /// <summary>
        /// 保存权限分组
        /// </summary>
        /// <param name="savePermissionGroupDto">保存参数</param>
        /// <returns></returns>
        public Task<PermissionGroupDto> SavePermissionGroupAsync(SavePermissionGroupDto savePermissionGroupDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                var newPermissionGroup = (await permissionGroupCommandService.SaveAsync(savePermissionGroupDto.MapTo<SavePermissionGroupParameter>()).ConfigureAwait(false)).MapTo<PermissionGroupDto>();
                await wctx.CommitAsync().ConfigureAwait(false);
                return newPermissionGroup;
            });
        }

        #endregion

        #region 删除权限分组

        /// <summary>
        /// 删除权限分组
        /// </summary>
        /// <param name="ids">权限分组编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeletePermissionGroupAsync(IEnumerable<long> ids)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await permissionGroupCommandService.DeleteByIdsAsync(ids).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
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
            await SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await permissionGroupCommandService.DisablePermissionGroupAsync(groupIds).ConfigureAwait(false);
                await wctx.CommitAsync();
            });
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
            await SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await permissionGroupCommandService.EnablePermissionGroupAsync(groupIds).ConfigureAwait(false);
                await wctx.CommitAsync();
            });
        }

        #endregion
    }
}