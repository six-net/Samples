using Sixnet.Model;
using SixnetTest.Module.DTO.Sys.PermissionGroups;

namespace SixnetTest.Module.Service.Sys.PermissionGroups
{
    /// <summary>
    /// 权限分组应用服务
    /// </summary>
    public interface IPermissionGroupService
    {
        #region 获取权限分组

        /// <summary>
        /// 获取权限分组
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<PermissionGroupDto> GetPermissionGroupAsync(PermissionGroupFilterDto filterDto);

        /// <summary>
        /// 获取权限分组列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<List<PermissionGroupDto>> GetPermissionGroupsAsync(PermissionGroupFilterDto filterDto);

        #endregion

        #region 获取权限分组的级联数据结构

        /// <summary>
        /// 获取权限分组的级联数据结构
        /// </summary>
        /// <returns></returns>
        Task<List<SixnetCascadingValue<long>>> GetPermissionGroupCascadeValuesAsync(PermissionGroupFilterDto filterDto);

        #endregion

        #region 保存权限分组

        /// <summary>
        /// 保存权限分组
        /// </summary>
        /// <param name="savePermissionGroupDto">保存参数</param>
        /// <returns></returns>
        Task<PermissionGroupDto> SavePermissionGroupAsync(SavePermissionGroupDto savePermissionGroupDto);

        #endregion

        #region 删除权限分组

        /// <summary>
        /// 删除权限分组
        /// </summary>
        /// <param name="ids">权限分组编号</param>
        /// <returns></returns>
        Task<SixnetResult> DeletePermissionGroupAsync(IEnumerable<long> ids);

        #endregion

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