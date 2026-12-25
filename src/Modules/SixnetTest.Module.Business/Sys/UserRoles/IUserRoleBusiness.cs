using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.DTO.Sys.UserRoles;

namespace SixnetTest.Module.Business.Sys.UserRoles
{
    /// <summary>
    /// 用户角色业务
    /// </summary>
    public interface IUserRoleBusiness
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="assignUserForRoleDto">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignUserForRoleDto assignUserForRoleDto);

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="assignRoleForUserDto">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignRoleForUserDto assignRoleForUserDto);

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="userRoleDtos">要解除分配的用户角色</param>
        /// <returns></returns>
        Task<SixnetResult> UnassignAsync(IEnumerable<UserRoleDto> userRoleDtos);

        #endregion

        #region 获取用户角色

        /// <summary>
        /// 获取用户角色
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<UserRoleDto> GetUserRoleAsync(UserRoleFilterDto filterDto);

        /// <summary>
        /// 获取用户角色列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<List<UserRoleDto>> GetUserRolesAsync(UserRoleFilterDto filterDto);

        /// <summary>
        /// 获取用户角色分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<SixnetPagingInfo<UserRoleDto>> GetUserRolePagingAsync(UserRoleFilterDto filterDto);

        #endregion
    }
}