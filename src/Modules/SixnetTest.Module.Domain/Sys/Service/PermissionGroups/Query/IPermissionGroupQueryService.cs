using Sixnet.Development.Domain.Service;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.PermissionGroups;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Query
{
    /// <summary>
    /// 权限分组查询服务
    /// </summary>
    public interface IPermissionGroupQueryService : ISixnetQueryService<PermissionGroup>
    {
        #region 获取权限分组的级联数据结构

        /// <summary>
        /// 获取权限分组的级联数据结构
        /// </summary>
        /// <returns></returns>
        Task<List<SixnetCascadingValue<long>>> GetPermissionGroupCascadeValuesAsync(PermissionGroupFilter filter);

        #endregion
    }
}