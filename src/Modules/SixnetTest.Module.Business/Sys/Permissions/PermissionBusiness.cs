using Sixnet.Development.Domain.Model;
using Sixnet.Development.Domain.Service;
using Sixnet.Development.Work;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.Permissions;
using SixnetTest.Module.Domain.Sys.Service.Permissions.Command;
using SixnetTest.Module.DTO.Sys.Permissions;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Business.Sys.Permissions
{
    /// <summary>
    /// 权限业务
    /// </summary>
    public class PermissionBusiness(IPermissionCommandService permissionCommandService,
            ISixnetQueryService<Permission> permissionQueryService) : IPermissionBusiness
    {
        #region 获取权限

        /// <summary>
        /// 获取权限
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<PermissionDto> GetPermissionAsync(PermissionFilterDto filterDto)
        {
            var permission = await permissionQueryService.GetAsync(filterDto.MapTo<PermissionFilter>()).ConfigureAwait(false);
            var permissionDto = await permission.MapToAsync<PermissionDto>(filterDto).ConfigureAwait(false);
            return permissionDto;
        }

        /// <summary>
        /// 获取权限列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<List<PermissionDto>> GetPermissionsAsync(PermissionFilterDto filterDto)
        {
            var permissions = await permissionQueryService.GetListAsync(filterDto.MapTo<PermissionFilter>()).ConfigureAwait(false);
            var permissionDtos = await permissions.MapToAsync<List<PermissionDto>>(filterDto).ConfigureAwait(false);
            return permissionDtos;
        }

        #endregion

        #region 保存权限

        /// <summary>
        /// 保存权限
        /// </summary>
        /// <param name="savePermissionDto">保存参数</param>
        /// <returns></returns>
        public Task<PermissionDto> SavePermissionAsync(SavePermissionDto savePermissionDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                var newPermission = (await permissionCommandService.SaveAsync(savePermissionDto.MapTo<SavePermissionParameter>()).ConfigureAwait(false)).MapTo<PermissionDto>();
                await wctx.CommitAsync().ConfigureAwait(false);
                return newPermission;
            });
        }

        #endregion

        #region 删除权限

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="ids">权限编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeletePermissionAsync(IEnumerable<long> ids)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await permissionCommandService.DeleteByIdsAsync(ids).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
        }

        #endregion
    }
}