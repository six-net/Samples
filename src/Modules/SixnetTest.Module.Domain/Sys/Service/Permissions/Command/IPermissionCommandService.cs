using Sixnet.Development.Domain.Service;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Permissions.Command
{
    /// <summary>
    /// 权限业务服务
    /// </summary>
    public interface IPermissionCommandService : ISixnetCommandService<Permission>
    {
        #region 禁用指定分组下的权限

        /// <summary>
        /// 禁用指定分组下的权限
        /// </summary>
        /// <param name="permissionGroupIds">权限分组编号</param>
        /// <returns></returns>
        Task DisablePermissionByGroupAsync(IEnumerable<long> permissionGroupIds);

        #endregion

        #region 启用指定分组下的权限

        /// <summary>
        /// 启用指定分组下的权限
        /// </summary>
        /// <param name="permissionGroupIds">权限分组编号</param>
        /// <returns></returns>
        Task EnablePermissionByGroupAsync(IEnumerable<long> permissionGroupIds);

        #endregion
    }
}