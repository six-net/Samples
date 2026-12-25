using Microsoft.AspNetCore.Mvc;
using Sixnet.Model;
using Sixnet.Web.Mvc.Controllers;
using SixnetTest.Module.Business.Sys.UserRoles;
using SixnetTest.Module.DTO.Sys.UserRoles;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 用户角色
    /// </summary>
    public class UserRoleController(IUserRoleBusiness userRoleBusiness) : ConsoleApiBaseController
    {
        #region 为角色分配用户

        /// <summary>
        /// 为角色分配用户
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("assign-user-for-role")]
        public Task AssignUserForRoleAsync(AssignUserForRoleDto request)
        {
            return userRoleBusiness.AssignAsync(request);
        }

        #endregion

        #region 为指定角色分配用户

        /// <summary>
        /// 为指定角色分配用户
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("assign-role-for-user")]
        public Task AssignRoleForUserAsync(AssignRoleForUserDto request)
        {
            return userRoleBusiness.AssignAsync(request);
        }

        #endregion

        #region 解除用户&角色的分配

        /// <summary>
        /// 解除用户&角色的分配
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("unassign-user-role")]
        public Task<SixnetResult> UnassignAsync(IEnumerable<UserRoleDto> request)
        {
            return userRoleBusiness.UnassignAsync(request);
        }

        #endregion

        #region 获取用户角色

        /// <summary>
        /// 获取用户角色列表
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-user-roles")]
        public Task<List<UserRoleDto>> GetUserRolesAsync(UserRoleFilterDto request)
        {
            return userRoleBusiness.GetUserRolesAsync(request);
        }

        #endregion
    }
}
