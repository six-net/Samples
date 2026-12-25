using Sixnet.Development.Work;
using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Domain.Sys.Roles;
using SixnetTest.Module.Domain.Sys.Service.Roles.Command;
using SixnetTest.Module.Domain.Sys.Service.Roles.Query;
using SixnetTest.Module.DTO.Sys.Roles;

namespace SixnetTest.Module.Business.Sys.Roles
{
    /// <summary>
    /// 角色业务
    /// </summary>
    public class RoleBusiness(IRoleCommandService roleCommandService,
            IRoleQueryService roleQueryService) : IRoleBusiness
    {
        #region 获取角色

        /// <summary>
        /// 获取角色
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<RoleDto> GetRoleAsync(RoleFilterDto filterDto)
        {
            var role = await roleQueryService.GetAsync(filterDto.MapTo<RoleFilter>()).ConfigureAwait(false);
            var roleDto = await role.MapToAsync<RoleDto>(filterDto).ConfigureAwait(false);
            return roleDto;
        }

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public async Task<List<RoleDto>> GetRolesAsync(RoleFilterDto filterDto)
        {
            var roles = await roleQueryService.GetListAsync(filterDto.MapTo<RoleFilter>()).ConfigureAwait(false);
            var roleDtos = await roles.MapToAsync<List<RoleDto>>(filterDto).ConfigureAwait(false);
            return roleDtos;
        }

        /// <summary>
        /// 获取角色分页
        /// </summary>
        /// <param name="filterDto"></param>
        /// <returns></returns>
        public async Task<SixnetPagingInfo<RoleDto>> GetRolePagingAsync(RoleFilterDto filterDto)
        {
            var rolePaging = await roleQueryService.GetPagingAsync(filterDto.MapTo<RoleFilter>()).ConfigureAwait(false);
            var roleDtoPaging = await rolePaging.ConvertToAsync<RoleDto>(filterDto).ConfigureAwait(false);
            return roleDtoPaging;
        }

        #endregion

        #region 保存角色

        /// <summary>
        /// 保存角色
        /// </summary>
        /// <param name="saveRoleDto">保存参数</param>
        /// <returns></returns>
        public Task<RoleDto> SaveRoleAsync(SaveRoleDto saveRoleDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                var newRole = (await roleCommandService.SaveAsync(saveRoleDto.MapTo<SaveRoleParameter>()).ConfigureAwait(false)).MapTo<RoleDto>();
                await wctx.CommitAsync().ConfigureAwait(false);
                return newRole;
            });
        }

        #endregion

        #region 删除角色

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="ids">角色编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeleteRoleAsync(IEnumerable<long> ids)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await roleCommandService.DeleteByIdsAsync(ids).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
        }

        #endregion

        #region 检查角色名是否存在

        /// <summary>
        /// 检查角色名是否存在
        /// </summary>
        /// <param name="existValueParameter">检查参数</param>
        /// <returns></returns>
        public Task<bool> ExistNameAsync(SixnetExistValueParameter<string, long> existValueParameter)
        {
            return roleQueryService.ExistNameAsync(existValueParameter);
        }

        #endregion
    }
}