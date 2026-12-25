using Sixnet.Development.Domain.Service;
using Sixnet.Development.Work;
using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Domain.Sys.RolePermissions;
using SixnetTest.Module.Domain.Sys.Service.RolePermissions.Command;
using SixnetTest.Module.DTO.Sys.RolePermissions;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Business.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限业务
    /// </summary>
    public class RolePermissionBusiness(IRolePermissionCommandService rolePermissionCommandService,
            ISixnetQueryService<RolePermission> rolePermissionQueryService) : IRolePermissionBusiness
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="assignPermissionForRoleDto">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignPermissionForRoleDto assignPermissionForRoleDto)
        {
            await SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await rolePermissionCommandService.AssignAsync(assignPermissionForRoleDto.MapTo<AssignPermissionForRoleParameter>());
                await wctx.CommitAsync();
            });
        }

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="assignRoleForPermissionDto">参数信息</param>
        /// <returns></returns>
        public async Task AssignAsync(AssignRoleForPermissionDto assignRoleForPermissionDto)
        {
            await SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await rolePermissionCommandService.AssignAsync(assignRoleForPermissionDto.MapTo<AssignRoleForPermissionParameter>());
                await wctx.CommitAsync();
            });
        }

        #endregion

        #region 解除角色&权限分配

        /// <summary>
        /// 解除角色&权限分配
        /// </summary>
        /// <param name="rolePermissionDtos">角色权限</param>
        /// <returns></returns>
        public Task<SixnetResult> UnassignAsync(IEnumerable<RolePermissionDto> rolePermissionDtos)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await rolePermissionCommandService.UnassignAsync(rolePermissionDtos.MapTo<List<RolePermission>>()).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
        }

        #endregion

        #region 获取角色权限

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<RolePermissionDto> GetRolePermissionAsync(RolePermissionFilterDto filterDto)
        {
            return (await rolePermissionQueryService.GetAsync(filterDto.MapTo<RolePermissionFilter>()).ConfigureAwait(false)).MapTo<RolePermissionDto>();
        }

        /// <summary>
        /// 获取角色权限列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<List<RolePermissionDto>> GetRolePermissionsAsync(RolePermissionFilterDto filterDto)
        {
            return (await rolePermissionQueryService.GetListAsync(filterDto.MapTo<RolePermissionFilter>()).ConfigureAwait(false)).MapTo<List<RolePermissionDto>>();
        }

        /// <summary>
        /// 获取角色权限分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<SixnetPagingInfo<RolePermissionDto>> GetRolePermissionPagingAsync(RolePermissionFilterDto filterDto)
        {
            var rolePermissionPaging = (await rolePermissionQueryService.GetPagingAsync(filterDto.MapTo<RolePermissionFilter>()).ConfigureAwait(false)).ConvertTo<RolePermissionDto>();
            return rolePermissionPaging;
        }

        #endregion
    }
}