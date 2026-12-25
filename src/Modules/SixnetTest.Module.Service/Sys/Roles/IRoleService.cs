using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.DTO.Sys.Roles;

namespace SixnetTest.Module.Service.Sys.Roles
{
    /// <summary>
    /// 角色应用服务
    /// </summary>
    public interface IRoleService
    {
        #region 获取角色

        /// <summary>
        /// 获取角色
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<RoleDto> GetRoleAsync(RoleFilterDto filterDto);

        /// <summary>
        /// 获取角色列表
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<List<RoleDto>> GetRolesAsync(RoleFilterDto filterDto);

        /// <summary>
        /// 获取角色分页
        /// </summary>
        /// <param name="filterDto">筛选条件</param>
        /// <returns></returns>
        Task<SixnetPagingInfo<RoleDto>> GetRolePagingAsync(RoleFilterDto filterDto);

        #endregion

        #region 保存角色

        /// <summary>
        /// 保存角色
        /// </summary>
        /// <param name="saveRoleDto">保存参数</param>
        /// <returns></returns>
        Task<RoleDto> SaveRoleAsync(SaveRoleDto saveRoleDto);

        #endregion

        #region 删除角色

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="ids">角色编号</param>
        /// <returns></returns>
        Task<SixnetResult> DeleteRoleAsync(IEnumerable<long> ids);

        #endregion

        #region 检查角色名是否存在

        /// <summary>
        /// 检查角色名是否存在
        /// </summary>
        /// <param name="existValueParameter">检查参数</param>
        /// <returns></returns>
        Task<bool> ExistNameAsync(SixnetExistValueParameter<string, long> existValueParameter);

        #endregion
    }
}