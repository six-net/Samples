using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Business.Sys.UserRoles;
using SixnetTest.Module.DTO.Sys.UserRoles;

namespace SixnetTest.Module.Service.Sys.UserRoles
{
    /// <summary>
    /// 用户角色应用服务
    /// </summary>
    public class UserRoleService(IUserRoleBusiness userRoleBusiness) : IUserRoleService
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="assignUserForRoleDto">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignUserForRoleDto assignUserForRoleDto)
        {
            return userRoleBusiness.AssignAsync(assignUserForRoleDto);
        }

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="assignRoleForUserDto">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignRoleForUserDto assignRoleForUserDto)
        {
            return userRoleBusiness.AssignAsync(assignRoleForUserDto);
        }

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="userRoleDtos">要解除分配的用户角色</param>
        /// <returns></returns>
        public Task<SixnetResult> UnassignAsync(IEnumerable<UserRoleDto> userRoleDtos)
        {
            return userRoleBusiness.UnassignAsync(userRoleDtos);
        }

        #endregion

        #region 获取用户角色

        /// <summary>
        /// 获取用户角色
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<UserRoleDto> GetUserRoleAsync(UserRoleFilterDto filterDto)
        {
            return userRoleBusiness.GetUserRoleAsync(filterDto);
        }
        /// <summary>
        /// 获取用户角色列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<List<UserRoleDto>> GetUserRolesAsync(UserRoleFilterDto filterDto)
        {
            return userRoleBusiness.GetUserRolesAsync(filterDto);
        }
        /// <summary>
        /// 获取用户角色分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<SixnetPagingInfo<UserRoleDto>> GetUserRolePagingAsync(UserRoleFilterDto filterDto)
        {
            return userRoleBusiness.GetUserRolePagingAsync(filterDto);
        }

        #endregion
    }
}