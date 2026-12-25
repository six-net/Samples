using Sixnet.Development.Domain.Service;
using Sixnet.Development.Work;
using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Domain.Sys.Service.UserRoles.Command;
using SixnetTest.Module.Domain.Sys.UserRoles;
using SixnetTest.Module.DTO.Sys.UserRoles;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Business.Sys.UserRoles
{
    /// <summary>
    /// 用户角色业务
    /// </summary>
    public class UserRoleBusiness(IUserRoleCommandService userRoleCommandService,
        ISixnetQueryService<UserRole> userRoleQueryService) : IUserRoleBusiness
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignUserForRoleDto parameter)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await userRoleCommandService.AssignAsync(parameter.MapTo<AssignUserForRoleParameter>());
                await wctx.CommitAsync();
            });
        }

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="parameter">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignRoleForUserDto parameter)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await userRoleCommandService.AssignAsync(parameter.MapTo<AssignRoleForUserParameter>());
                await wctx.CommitAsync();
            });
        }

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="userRoles">要解除分配的用户角色</param>
        /// <returns></returns>
        public Task<SixnetResult> UnassignAsync(IEnumerable<UserRoleDto> userRoles)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await userRoleCommandService.UnassignAsync(userRoles.MapTo<List<UserRole>>()).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
        }

        #endregion

        #region 获取用户角色

        /// <summary>
        /// 获取用户角色
        /// </summary>
        /// <param name="filter">筛选条件</param>
        /// <returns></returns>
        public async Task<UserRoleDto> GetUserRoleAsync(UserRoleFilterDto filter)
        {
            var userRole = (await userRoleQueryService.GetAsync(filter.MapTo<UserRoleFilter>()).ConfigureAwait(false)).MapTo<UserRoleDto>();
            return userRole;
        }

        /// <summary>
        /// 获取用户角色列表
        /// </summary>
        /// <param name="filter">筛选条件</param>
        /// <returns></returns>
        public async Task<List<UserRoleDto>> GetUserRolesAsync(UserRoleFilterDto filter)
        {
            var userRoles = (await userRoleQueryService.GetListAsync(filter.MapTo<UserRoleFilter>()).ConfigureAwait(false)).MapTo<List<UserRoleDto>>();
            return userRoles;
        }

        /// <summary>
        /// 获取用户角色分页
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public async Task<SixnetPagingInfo<UserRoleDto>> GetUserRolePagingAsync(UserRoleFilterDto filter)
        {
            var userRolePaging = (await userRoleQueryService.GetPagingAsync(filter.MapTo<UserRoleFilter>()).ConfigureAwait(false)).ConvertTo<UserRoleDto>();
            return userRolePaging;
        }

        #endregion
    }
}