using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.DTO.Sys.RolePermissions;

namespace SixnetTest.Module.Business.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限业务
    /// </summary>
    public interface IRolePermissionBusiness
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="assignPermissionForRoleDto">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignPermissionForRoleDto assignPermissionForRoleDto);

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="assignRoleForPermissionDto">参数信息</param>
        /// <returns></returns>
        Task AssignAsync(AssignRoleForPermissionDto assignRoleForPermissionDto);

        #endregion

        #region 解除角色&权限分配

        /// <summary>
        /// 解除角色&权限分配
        /// </summary>
        /// <param name="rolePermissionDtos">角色权限</param>
        /// <returns></returns>
        Task<SixnetResult> UnassignAsync(IEnumerable<RolePermissionDto> rolePermissionDtos);

        #endregion

        #region 获取角色权限

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<RolePermissionDto> GetRolePermissionAsync(RolePermissionFilterDto filterDto);

        /// <summary>
        /// 获取角色权限列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<List<RolePermissionDto>> GetRolePermissionsAsync(RolePermissionFilterDto filterDto);

        /// <summary>
        /// 获取角色权限分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<SixnetPagingInfo<RolePermissionDto>> GetRolePermissionPagingAsync(RolePermissionFilterDto filterDto);

        #endregion
    }
}