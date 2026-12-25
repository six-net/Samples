using Microsoft.AspNetCore.Mvc;
using Sixnet.Model;
using Sixnet.Web.Mvc.Controllers;
using SixnetTest.Module.DTO.Sys.RolePermissions;
using SixnetTest.Module.Service.Sys.RolePermissions;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 角色权限
    /// </summary>
    public class RolePermissionController(IRolePermissionService rolePermissionService) : ConsoleApiBaseController
    {
        #region 为指定角色分配权限

        /// <summary>
        /// 为指定角色分配权限
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("assign-permission-for-role")]
        public Task AssignPermissionForRoleAsync(AssignPermissionForRoleDto request)
        {
            return rolePermissionService.AssignAsync(request);
        }

        #endregion

        #region 为指定权限分配角色

        /// <summary>
        /// 为指定权限分配角色
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("assign-role-for-permission")]
        public Task AssignRoleForPermissionAsync(AssignRoleForPermissionDto request)
        {
            return rolePermissionService.AssignAsync(request);
        }

        #endregion

        #region 解除角色_权限分配

        /// <summary>
        /// 解除角色_权限分配
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("unassign-role-permission")]
        public Task<SixnetResult> UnassignRolePermissionAsync(IEnumerable<RolePermissionDto> request)
        {
            return rolePermissionService.UnassignAsync(request);
        }

        #endregion

        #region 获取角色权限

        /// <summary>
        /// 获取角色权限
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-role-permissions")]
        public Task<List<RolePermissionDto>> GetRolePermissionsAsync(RolePermissionFilterDto request)
        {
            return rolePermissionService.GetRolePermissionsAsync(request);
        }

        #endregion
    }
}
