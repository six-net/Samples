using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.UserRoles
{
    /// <summary>
    /// 用户角色筛选条件
    /// </summary>
    public class UserRoleFilter : SixnetPagingFilter
    {
        #region Properties

        /// <summary>
        /// 用户编号
        /// </summary>
        public List<long> UserIds { get; set; }

        /// <summary>
        /// 角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 角色状态
        /// </summary>
        public RoleStatus? RoleStatus { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var userRoleQueryable = SixnetQuerier.Create<UserRole>();

            userRoleQueryable
            .WhereIf(!UserIds.IsNullOrEmpty(), c => UserIds.Contains(c.UserId))
            .WhereIf(!RoleIds.IsNullOrEmpty(), c => RoleIds.Contains(c.RoleId))
            .InnerJoinIf<Role>(RoleStatus.HasValue, (ur, r) => ur.RoleId == r.Id && r.Status == RoleStatus);

            return userRoleQueryable;
        }

        #endregion
    }
}