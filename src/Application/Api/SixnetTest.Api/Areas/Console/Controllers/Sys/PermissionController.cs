using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sixnet.Model;
using Sixnet.Web.Mvc.Controllers;
using Sixnet.Web.Security.Authorization;
using SixnetTest.Models;
using SixnetTest.Module.DTO.Sys.Permissions;
using SixnetTest.Module.DTO.Sys.PermissionGroups;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Service.Sys.Permissions;
using SixnetTest.Module.Service.Sys.PermissionGroups;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 权限管理
    /// </summary>
    public class PermissionController(IPermissionService permissionService
            , IPermissionGroupService permissionGroupService) : ConsoleApiBaseController
    {
        #region 获取权限

        /// <summary>
        /// 获取权限分组列表
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("get-permissions")]
        [SuperAction]
        public async Task<List<SixnetCascadingValue<long>>> GetPermissionsAsync(PermissionFilterDto request)
        {
            var permissions = await permissionService.GetPermissionsAsync(request).ConfigureAwait(false);
            return permissions?.OrderBy(c => c.Sequence).Select(c => new SixnetCascadingValue<long>()
            {
                Level = 0,
                Label = c.Name,
                Sequence = c.Sequence,
                Value = c.Id,
                SourceData = c,
                IsLeaf = true
            }).ToList();
        }

        #endregion

        #region 获取权限详情

        /// <summary>
        /// 获取权限详情
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("get-permission-detail")]
        [HttpPost]
        [SuperAction]
        public async Task<DataDetailResult<PermissionDto>> GetPermissionDetailAsync(SixnetLongId request)
        {
            // 获取数据
            PermissionDto data = null;
            if (request?.Id > 0)
            {
                var filter = new PermissionFilterDto()
                {
                    Ids = new List<long>(1) { request.Id }
                };
                data = await permissionService.GetPermissionAsync(filter);
            }

            // 获取配置
            var options = new
            {
                // 权限状态
                Status = PermissionStatus.Enable.GetEnumNameValues(),
                // 验证规则
                FormRules = PermissionDto.GetAsyncValidatorRules(),
                // 权限分组
                PermissionGroups = await permissionGroupService.GetPermissionGroupCascadeValuesAsync(null).ConfigureAwait(false)
            };

            return new DataDetailResult<PermissionDto>()
            {
                Data = data,
                Options = options
            };
        }

        #endregion

        #region 保存权限

        /// <summary>
        /// 保存权限
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("save-permission")]
        [HttpPost]
        [SuperAction]
        public async Task<PermissionDto> SavePermissionAsync(SavePermissionDto request)
        {
            var newPermission = await permissionService.SavePermissionAsync(request).ConfigureAwait(false);
            return (await GetPermissionDetailAsync(new SixnetLongId()
            {
                Id = newPermission?.Id ?? 0
            }).ConfigureAwait(false))?.Data;
        }

        #endregion

        #region 删除权限

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("delete-permission")]
        [HttpPost]
        [SuperAction]
        public Task<SixnetResult> DeletePermissionAsync(SixnetLongIds request)
        {
            return permissionService.DeletePermissionAsync(request.Ids);
        }

        #endregion

        #region 获取所有权限字典

        /// <summary>
        /// 获取所有权限字典
        /// </summary>
        /// <returns></returns>
        [Route("get-all-permission-dict")]
        [HttpPost]
        [AllowAnonymous]
        public async Task<Dictionary<string, Dictionary<string, string>>> GetAllPermissionsAsync()
        {
            var permissionGroups = await permissionGroupService.GetPermissionGroupsAsync(new PermissionGroupFilterDto()).ConfigureAwait(false);
            if (permissionGroups.IsNullOrEmpty())
            {
                return new Dictionary<string, Dictionary<string, string>>(0);
            }
            var permissions = await permissionService.GetPermissionsAsync(new PermissionFilterDto()).ConfigureAwait(false);
            if (permissions.IsNullOrEmpty())
            {
                return new Dictionary<string, Dictionary<string, string>>(0);
            }
            var permissionGroupDict = permissionGroups.GroupBy(c => c.FuncModuleCode, c => c.Id).ToDictionary(c => c.Key, c => c.Select(cv => cv).ToList());
            var permissionDict = new Dictionary<string, Dictionary<string, string>>();
            foreach (var groupItem in permissionGroupDict)
            {
                var permissionGroupIds = groupItem.Value;
                if (!permissionGroupIds.IsNullOrEmpty())
                {
                    permissionDict[groupItem.Key.ToCamelCase()] = permissions.Where(c => permissionGroupIds.Contains(c.PermissionGroupId)).ToDictionary(c => c.Code, c => c.Id.ToString());
                }
            }
            return permissionDict;
        }

        #endregion
    }
}
