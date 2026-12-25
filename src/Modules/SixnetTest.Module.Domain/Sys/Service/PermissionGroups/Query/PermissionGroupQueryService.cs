using Sixnet.Development.Domain.Service;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.PermissionGroups;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Query
{
    /// <summary>
    /// 权限分组查询服务
    /// </summary>
    public class PermissionGroupQueryService(ISixnetQueryService<Permission> permissionQueryService) : SixnetBaseQueryService<PermissionGroup>, IPermissionGroupQueryService
    {
        #region 获取权限分组的级联数据结构

        /// <summary>
        /// 获取权限分组的级联数据结构
        /// </summary>
        /// <returns></returns>
        public async Task<List<SixnetCascadingValue<long>>> GetPermissionGroupCascadeValuesAsync(PermissionGroupFilter filter)
        {
            var loadPermission = filter?.LoadPermission ?? false;
            Dictionary<long, List<Permission>> allPermissionDict = null;
            if (loadPermission)
            {
                allPermissionDict = (await permissionQueryService.GetAllAsync().ConfigureAwait(false))
                    .GroupBy(p => p.PermissionGroupId)
                    .ToDictionary(pg => pg.Key, pg => pg.ToList());
                allPermissionDict ??= new Dictionary<long, List<Permission>>(0);
            }
            var allPermissionGroups = await GetListAsync(filter).ConfigureAwait(false);
            return allPermissionGroups.GetCascadingValues(pg => pg.ParentId < 1
            , pg => pg.Name, pg => pg.Id, pg => pg.ParentId, pg => pg.Sequence
            , (pg, cv) =>
            {
                if (loadPermission && allPermissionDict.TryGetValue(pg.Id, out var groupPermissions))
                {
                    cv.Children = groupPermissions.Select(p => new SixnetCascadingValue<long>()
                    {
                        IsLeaf = true,
                        SourceData = p,
                        Label = p.Name,
                        Level = cv.Level + 1,
                        Sequence = p.Sequence,
                        Value = p.Id,
                    }).ToList();
                }
                return true;
            }, !loadPermission);
        }

        #endregion
    }
}