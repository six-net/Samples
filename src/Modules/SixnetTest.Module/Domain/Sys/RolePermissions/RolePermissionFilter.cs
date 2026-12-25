using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限筛选条件
    /// </summary>
    public class RolePermissionFilter : SixnetPagingFilter
    {
        #region Properties

        /// <summary>
        /// 角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 权限编号
        /// </summary>
        public List<long> PermissionIds { get; set; }

        /// <summary>
        /// 权限状态
        /// </summary>
        public PermissionStatus? PermissionStatus { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var rolePermissionQueryable = SixnetQuerier.Create<RolePermission>();

            rolePermissionQueryable
            .WhereIf(!RoleIds.IsNullOrEmpty(), c => RoleIds.Contains(c.RoleId))
            .WhereIf(!PermissionIds.IsNullOrEmpty(), c => PermissionIds.Contains(c.PermissionId))
            .InnerJoinIf<Permission>(PermissionStatus.HasValue, (rp, p) => rp.PermissionId == p.Id && p.Status == PermissionStatus);

            return rolePermissionQueryable;
        }

        #endregion
    }
}