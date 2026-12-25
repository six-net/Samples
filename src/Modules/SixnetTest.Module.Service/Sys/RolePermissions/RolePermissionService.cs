using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Business.Sys.RolePermissions;
using SixnetTest.Module.DTO.Sys.RolePermissions;

namespace SixnetTest.Module.Service.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限应用服务
    /// </summary>
    public class RolePermissionService(IRolePermissionBusiness rolePermissionBusiness) : IRolePermissionService
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="assignPermissionForRoleDto">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignPermissionForRoleDto assignPermissionForRoleDto)
        {
            return rolePermissionBusiness.AssignAsync(assignPermissionForRoleDto);
        }

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="assignRoleForPermissionDto">参数信息</param>
        /// <returns></returns>
        public Task AssignAsync(AssignRoleForPermissionDto assignRoleForPermissionDto)
        {
            return rolePermissionBusiness.AssignAsync(assignRoleForPermissionDto);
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
            return rolePermissionBusiness.UnassignAsync(rolePermissionDtos);
        }

        #endregion

        #region 获取角色权限

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<RolePermissionDto> GetRolePermissionAsync(RolePermissionFilterDto filterDto)
        {
            return rolePermissionBusiness.GetRolePermissionAsync(filterDto);
        }

        /// <summary>
        /// 获取角色权限列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<List<RolePermissionDto>> GetRolePermissionsAsync(RolePermissionFilterDto filterDto)
        {
            return rolePermissionBusiness.GetRolePermissionsAsync(filterDto);
        }

        /// <summary>
        /// 获取角色权限分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<SixnetPagingInfo<RolePermissionDto>> GetRolePermissionPagingAsync(RolePermissionFilterDto filterDto)
        {
            return rolePermissionBusiness.GetRolePermissionPagingAsync(filterDto);
        }

        #endregion
    }
}