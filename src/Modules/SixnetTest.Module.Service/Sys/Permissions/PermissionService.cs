using Sixnet.Model;
using SixnetTest.Module.Business.Sys.Permissions;
using SixnetTest.Module.DTO.Sys.Permissions;

namespace SixnetTest.Module.Service.Sys.Permissions
{
    /// <summary>
    /// 权限应用服务
    /// </summary>
    public class PermissionService(IPermissionBusiness permissionBusiness) : IPermissionService
    {
        #region 获取权限

        /// <summary>
        /// 获取权限
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<PermissionDto> GetPermissionAsync(PermissionFilterDto filterDto)
        {
            return permissionBusiness.GetPermissionAsync(filterDto);
        }
        /// <summary>
        /// 获取权限列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        public Task<List<PermissionDto>> GetPermissionsAsync(PermissionFilterDto filterDto)
        {
            return permissionBusiness.GetPermissionsAsync(filterDto);
        }

        #endregion

        #region 保存权限

        /// <summary>
        /// 保存权限
        /// </summary>
        /// <param name="savePermissionDto">保存参数</param>
        /// <returns></returns>
        public Task<PermissionDto> SavePermissionAsync(SavePermissionDto savePermissionDto)
        {
            return permissionBusiness.SavePermissionAsync(savePermissionDto);
        }

        #endregion

        #region 删除权限

        /// <summary>
        /// 删除权限
        /// </summary>
        /// <param name="ids">权限编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeletePermissionAsync(IEnumerable<long> ids)
        {
            return permissionBusiness.DeletePermissionAsync(ids);
        }

        #endregion

    }
}