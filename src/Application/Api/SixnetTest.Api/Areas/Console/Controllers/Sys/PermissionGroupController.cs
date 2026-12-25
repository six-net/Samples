using Microsoft.AspNetCore.Mvc;
using Sixnet.Model;
using Sixnet.Web.Mvc.Controllers;
using Sixnet.Web.Security.Authorization;
using SixnetTest.Models;
using SixnetTest.Module.DTO.Sys.PermissionGroups;
using SixnetTest.Module.Service.Sys.PermissionGroups;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 权限分组管理
    /// </summary>
    public class PermissionGroupController(IPermissionGroupService permissionGroupService) : ConsoleApiBaseController
    {
        #region 获取权限分组

        /// <summary>
        /// 获取权限分组
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-cascading-permission-groups")]
        public async Task<List<SixnetCascadingValue<long>>> GetCascadingPermissionGroupsAsync(PermissionGroupFilterDto request)
        {
            return await permissionGroupService.GetPermissionGroupCascadeValuesAsync(request).ConfigureAwait(false);
        }

        #endregion

        #region 获取权限分组列表

        /// <summary>
        /// 获取权限分组列表
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-permission-groups")]
        public async Task<List<SixnetCascadingValue<long>>> GetPermissionGroupsAsync(PermissionGroupFilterDto request)
        {
            var permissionGroups = await permissionGroupService.GetPermissionGroupsAsync(request).ConfigureAwait(false);
            return permissionGroups?.OrderBy(c => c.Sequence).Select(c => new SixnetCascadingValue<long>()
            {
                Level = 0,
                Label = c.Name,
                Sequence = c.Sequence,
                Value = c.Id,
                SourceData = c
            }).ToList();
        }

        #endregion

        #region 获取权限分组详情

        /// <summary>
        /// 获取权限分组详情
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-permission-group-detail")]
        [SuperAction]
        public async Task<DataDetailResult<PermissionGroupDto>> GetPermissionGroupDetailAsync(SixnetLongId request)
        {
            // 获取数据
            PermissionGroupDto data = null;
            if (request?.Id > 0)
            {
                data = await permissionGroupService.GetPermissionGroupAsync(new PermissionGroupFilterDto()
                {
                    Ids = new List<long>()
                    {
                        request.Id
                    }
                });
            }

            // 配置
            var options = new
            {
                // 验证规则
                FormRules = PermissionGroupDto.GetAsyncValidatorRules(),
                // 上级分组
                ParentGroups = await permissionGroupService.GetPermissionGroupCascadeValuesAsync(new PermissionGroupFilterDto()
                {
                    ExcludeIds = request.Id > 0 ? new List<long>(1) { request.Id } : null
                }).ConfigureAwait(false)
            };

            return new DataDetailResult<PermissionGroupDto>()
            {
                Data = data,
                Options = options
            };
        }

        #endregion

        #region 保存权限分组

        /// <summary>
        /// 保存权限分组
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("save-permission-group")]
        [SuperAction]
        public Task<PermissionGroupDto> SavePermissionGroupAsync(SavePermissionGroupDto request)
        {
            return permissionGroupService.SavePermissionGroupAsync(request);
        }

        #endregion

        #region 删除权限分组

        /// <summary>
        /// 删除权限分组
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("delete-permission-group")]
        [SuperAction]
        public Task DeletePermissionGroupAsync(SixnetLongIds request)
        {
            return permissionGroupService.DeletePermissionGroupAsync(request.Ids);
        }

        #endregion

        #region 禁用权限分组

        /// <summary>
        /// 禁用权限分组
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("disable-permission-group")]
        public Task DisablePermissionGroupAsync(SixnetLongIds request)
        {
            return permissionGroupService.DisablePermissionGroupAsync(request.Ids);
        }

        #endregion

        #region 启用权限分组

        /// <summary>
        /// 启用权限分组
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("enable-permission-group")]
        public Task EnablePermissionGroupAsync(SixnetLongIds request)
        {
            return permissionGroupService.EnablePermissionGroupAsync(request.Ids);
        }

        #endregion
    }
}
