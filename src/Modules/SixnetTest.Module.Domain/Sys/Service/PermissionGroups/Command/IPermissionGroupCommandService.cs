using Sixnet.Development.Domain.Service;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.PermissionGroups.Command
{
    /// <summary>
    /// 权限分组业务服务
    /// </summary>
    public interface IPermissionGroupCommandService : ISixnetCommandService<PermissionGroup>
    {
        #region 禁用权限分组

        /// <summary>
        /// 禁用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        Task DisablePermissionGroupAsync(IEnumerable<long> groupIds);

        #endregion

        #region 启用权限分组

        /// <summary>
        /// 启用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        Task EnablePermissionGroupAsync(IEnumerable<long> groupIds);

        #endregion
    }
}