using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Roles
{
    /// <summary>
    /// 角色筛选条件
    /// </summary>
    public class RoleFilter : SixnetPagingFilter
    {
        #region Properties

        /// <summary>
        /// 编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public RoleStatus? Status { get; set; }

        /// <summary>
        /// 中心编号
        /// </summary>
        public long? CenterId { get; set; }

        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTimeOffset? StartCreateDate { get; set; }
        /// <summary>

        /// 结束创建时间
        /// </summary>
        public DateTimeOffset? EndCreateDate { get; set; }

        /// <summary>
        /// 创建人编号
        /// </summary>
        public long? CreateUserId { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateUserName { get; set; }

        /// <summary>
        /// 开始更新时间
        /// </summary>
        public DateTimeOffset? StartUpdateDate { get; set; }
        /// <summary>

        /// 结束更新时间
        /// </summary>
        public DateTimeOffset? EndUpdateDate { get; set; }

        /// <summary>
        /// 更新人编号
        /// </summary>
        public long? UpdateUserId { get; set; }

        /// <summary>
        /// 更新人名称
        /// </summary>
        public string UpdateUserName { get; set; }

        /// <summary>
        /// 分配了的用户编号
        /// </summary>
        public List<long> UserIds { get; set; }

        /// <summary>
        /// 排除绑定的用户
        /// </summary>
        public List<long> ExcludeUserIds { get; set; }

        /// <summary>
        /// 已分配的权限编号
        /// </summary>
        public List<long> PermissionIds { get; set; }

        /// <summary>
        /// 排除已分配的权限编号
        /// </summary>
        public List<long> ExcludePermissionIds { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var roleQueryable = SixnetQuerier.Create<Role>();

            #region 角色用户

            // 已绑定过的用户
            ISixnetQueryable<UserRole> bindingUserQueryable = null;
            if (!UserIds.IsNullOrEmpty())
            {
                bindingUserQueryable = SixnetQuerier.Create<UserRole>(bur => UserIds.Contains(bur.UserId));
            }
            // 排除绑定的用户
            ISixnetQueryable<UserRole> excludeUserQueryable = null;
            if (!ExcludeUserIds.IsNullOrEmpty())
            {
                excludeUserQueryable = SixnetQuerier.Create<UserRole>(exur => ExcludeUserIds.Contains(exur.UserId));
            }

            #endregion

            #region 角色权限

            // 已分配权限
            ISixnetQueryable<RolePermission> bindingPermissionQueryable = null;
            if (!PermissionIds.IsNullOrEmpty())
            {
                bindingPermissionQueryable = SixnetQuerier.Create<RolePermission>(rp => PermissionIds.Contains(rp.PermissionId));
            }

            // 排除已分配权限
            ISixnetQueryable<RolePermission> excludePermissionQueryable = null;
            if (!ExcludePermissionIds.IsNullOrEmpty())
            {
                excludePermissionQueryable = SixnetQuerier.Create<RolePermission>(exrp => ExcludePermissionIds.Contains(exrp.PermissionId));
            }

            #endregion

            roleQueryable
            .WhereIf(!Ids.IsNullOrEmpty(), c => Ids.Contains(c.Id))
            .WhereIf(!string.IsNullOrWhiteSpace(Name), c => c.Name.Contains(Name))
            .WhereIf(!string.IsNullOrWhiteSpace(Description), c => c.Description == Description)
            .WhereIf(Status.HasValue, c => c.Status == Status)
            .WhereIf(StartCreateDate.HasValue, c => c.CreateDate >= StartCreateDate)
            .WhereIf(EndCreateDate.HasValue, c => c.CreateDate < EndCreateDate.AsFilterEndDateTime(true))
            .WhereIf(CreateUserId.HasValue, c => c.CreateUserId == CreateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(CreateUserName), c => c.CreateUserName == CreateUserName)
            .WhereIf(StartUpdateDate.HasValue, c => c.UpdateDate >= StartUpdateDate)
            .WhereIf(EndUpdateDate.HasValue, c => c.UpdateDate < EndUpdateDate.AsFilterEndDateTime(true))
            .WhereIf(UpdateUserId.HasValue, c => c.UpdateUserId == UpdateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(UpdateUserName), c => c.UpdateUserName == UpdateUserName)
            .InnerJoinIf<UserRole>(bindingUserQueryable != null, bindingUserQueryable, (r, bur) => r.Id == bur.RoleId)
            .LeftJoinIf<UserRole>(excludeUserQueryable != null, excludeUserQueryable, (r, bur, exur) => r.Id == exur.RoleId)
            .WhereIf(excludeUserQueryable != null, (r, bur, exur) => SixnetDbFunc.IsNull(exur.RoleId))
            .InnerJoinIf<RolePermission>(bindingPermissionQueryable != null, bindingPermissionQueryable, (r, bur, exur, brp) => r.Id == brp.RoleId)
            .LeftJoinIf<RolePermission>(excludePermissionQueryable != null, excludePermissionQueryable, (r, bur, exur, brp, exrp) => r.Id == exrp.RoleId)
            .WhereIf(excludePermissionQueryable != null, (r, bur, exur, brp, exrp) => SixnetDbFunc.IsNull(exrp.RoleId));
            return roleQueryable;
        }

        #endregion
    }
}