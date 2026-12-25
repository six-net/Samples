using Microsoft.AspNetCore.Mvc;
using Sixnet.Model;
using Sixnet.Model.Paging;
using Sixnet.Web.Mvc.Controllers;
using SixnetTest.Models;
using SixnetTest.Module.DTO.Sys.Roles;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Service.Sys.Roles;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 角色
    /// </summary>
    public class RoleController(IRoleService roleService) : ConsoleApiBaseController
    {
        #region 查询角色

        /// <summary>
        /// 查询角色
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("query-role")]
        [HttpPost]
        public Task<SixnetPagingInfo<RoleDto>> GetRolePagingAsync(RoleFilterDto request)
        {
            return roleService.GetRolePagingAsync(request);
        }

        #endregion

        #region 获取角色级联信息

        /// <summary>
        /// 获取角色级联信息
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-cascading-roles")]
        public async Task<List<SixnetCascadingValue<long>>> GetCascadingRolesAsync(RoleFilterDto request)
        {
            var roles = await roleService.GetRolesAsync(request).ConfigureAwait(false);
            return roles.Select(r => new SixnetCascadingValue<long>()
            {
                Value = r.Id,
                Label = r.Name,
                IsLeaf = true,
                Level = 1,
                Sequence = r.Id,
                SourceData = r
            }).OrderBy(c => c.Sequence).ToList();
        }

        #endregion

        #region 获取角色详情

        /// <summary>
        /// 获取角色详情
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("get-role-detail")]
        [HttpPost]
        public async Task<DataDetailResult<RoleDto>> GetRoleDetailAsync(SixnetLongId request)
        {
            // 获取数据
            RoleDto data = null;
            if (request?.Id > 0)
            {
                var filter = new RoleFilterDto()
                {
                    Ids = new List<long>(1) { request.Id }
                };
                data = await roleService.GetRoleAsync(filter);
            }

            // 配置
            var options = new
            {
                // 角色状态
                Status = RoleStatus.Enable.GetEnumNameValues(),
                // 验证规则
                FormRules = RoleDto.GetAsyncValidatorRules()
            };

            return new DataDetailResult<RoleDto>()
            {
                Data = data,
                Options = options
            };
        }

        #endregion

        #region 保存角色

        /// <summary>
        /// 保存角色
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("save-role")]
        [HttpPost]
        public async Task<RoleDto> SaveRoleAsync(SaveRoleDto request)
        {
            var newRole = await roleService.SaveRoleAsync(request).ConfigureAwait(false);
            return (await GetRoleDetailAsync(new SixnetLongId() { Id = newRole.Id }).ConfigureAwait(false))?.Data;
        }

        #endregion

        #region 删除角色

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("delete-role")]
        [HttpPost]
        public Task<SixnetResult> DeleteRoleAsync(SixnetLongIds request)
        {
            return roleService.DeleteRoleAsync(request.Ids);
        }

        #endregion

        #region 检查角色名是否存在

        /// <summary>
        /// 检查角色名是否存在
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("exist-role-name")]
        [HttpPost]
        public Task<bool> ExistRoleNameAsync(SixnetExistValueParameter<string, long> request)
        {
            return roleService.ExistNameAsync(request);
        }

        #endregion
    }
}