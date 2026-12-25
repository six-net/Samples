using Sixnet.Model;
using SixnetTest.Module.Business.Sys.PermissionGroups;
using SixnetTest.Module.DTO.Sys.PermissionGroups;

namespace SixnetTest.Module.Service.Sys.PermissionGroups
{
    /// <summary>
    /// 权限分组应用服务
    /// </summary>
    public class PermissionGroupService(IPermissionGroupBusiness permissionGroupBusiness) : IPermissionGroupService
    {
        #region 获取权限分组

        /// <summary>
        /// 获取权限分组
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<PermissionGroupDto> GetPermissionGroupAsync(PermissionGroupFilterDto filterDto)
        {
            return permissionGroupBusiness.GetPermissionGroupAsync(filterDto);
        }
        /// <summary>
        /// 获取权限分组列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<List<PermissionGroupDto>> GetPermissionGroupsAsync(PermissionGroupFilterDto filterDto)
        {
            return permissionGroupBusiness.GetPermissionGroupsAsync(filterDto);
        }

        #endregion

        #region 获取权限分组的级联数据结构

        /// <summary>
        /// 获取权限分组的级联数据结构
        /// </summary>
        /// <returns></returns>
        public Task<List<SixnetCascadingValue<long>>> GetPermissionGroupCascadeValuesAsync(PermissionGroupFilterDto filterDto)
        {
            return permissionGroupBusiness.GetPermissionGroupCascadeValuesAsync(filterDto);
        }

        #endregion

        #region 保存权限分组

        /// <summary>
        /// 保存权限分组
        /// </summary>
        /// <param name="savePermissionGroupDto">保存参数</param>
        /// <returns></returns>
        public Task<PermissionGroupDto> SavePermissionGroupAsync(SavePermissionGroupDto savePermissionGroupDto)
        {
            return permissionGroupBusiness.SavePermissionGroupAsync(savePermissionGroupDto);
        }

        #endregion

        #region 删除权限分组

        /// <summary>
        /// 删除权限分组
        /// </summary>
        /// <param name="ids">权限分组编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeletePermissionGroupAsync(IEnumerable<long> ids)
        {
            return permissionGroupBusiness.DeletePermissionGroupAsync(ids);
        }

        #endregion

        #region 禁用权限分组

        /// <summary>
        /// 禁用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        public Task DisablePermissionGroupAsync(IEnumerable<long> groupIds)
        {
            return permissionGroupBusiness.DisablePermissionGroupAsync(groupIds);
        }

        #endregion

        #region 启用权限分组

        /// <summary>
        /// 启用权限分组
        /// </summary>
        /// <param name="groupIds">权限分组编号</param>
        /// <returns></returns>
        public Task EnablePermissionGroupAsync(IEnumerable<long> groupIds)
        {
            return permissionGroupBusiness.EnablePermissionGroupAsync(groupIds);
        }

        #endregion
    }
}