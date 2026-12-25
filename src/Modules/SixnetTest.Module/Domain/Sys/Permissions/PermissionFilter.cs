using Sixnet.Development.Queryable;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Permissions
{
    /// <summary>
    /// 权限筛选条件
    /// </summary>
    public class PermissionFilter : SixnetQueryableFilter
    {
        #region Properties

        /// <summary>
        /// 编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 权限码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public PermissionStatus? Status { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 权限组编号
        /// </summary>
        public long? PermissionGroupId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public float? Sequence { get; set; }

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
        /// 已归档
        /// </summary>
        public bool? IsArchived { get; set; }

        /// <summary>
        /// 权限码/名称匹配关键字
        /// </summary>
        public string MateKey { get; set; }

        /// <summary>
        /// 分配的角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 排除的角色编号
        /// </summary>
        public List<long> ExcludeRoleIds { get; set; }

        /// <summary>
        /// 用户编号
        /// </summary>
        public List<long> UserIds { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var permissionQueryable = SixnetQuerier.Create<Permission>();

            #region 角色权限

            // 分配的角色
            ISixnetQueryable<RolePermission> bindingRoleQueryable = null;
            if (!RoleIds.IsNullOrEmpty())
            {
                bindingRoleQueryable = SixnetQuerier.Create<RolePermission>(rp => RoleIds.Contains(rp.RoleId));
            }
            if (!UserIds.IsNullOrEmpty())
            {
                var userRoleQueryable = SixnetQuerier.Create<Role>()
                    .InnerJoin<UserRole>((r, ur) => r.Id == ur.RoleId && UserIds.Contains(ur.UserId));
                var userRolePermissionQueryable = SixnetQuerier.Create<RolePermission>()
                    .InnerJoin<Role>(SixnetQuerier.Create<Role>().From(userRoleQueryable), (rp, r) => rp.RoleId == r.Id);
                bindingRoleQueryable = bindingRoleQueryable == null
                    ? SixnetQuerier.Create<RolePermission>().From(userRolePermissionQueryable)
                    : bindingRoleQueryable.Union(userRolePermissionQueryable);
            }

            // 排除的角色
            ISixnetQueryable<RolePermission> excludeRoleQueryable = null;
            if (!ExcludeRoleIds.IsNullOrEmpty())
            {
                excludeRoleQueryable = SixnetQuerier.Create<RolePermission>(rp => ExcludeRoleIds.Contains(rp.RoleId));
            }

            #endregion

            permissionQueryable
            .WhereIf(!Ids.IsNullOrEmpty(), c => Ids.Contains(c.Id))
            .WhereIf(!string.IsNullOrWhiteSpace(Code), c => c.Code == Code)
            .WhereIf(!string.IsNullOrWhiteSpace(Name), c => c.Name == Name)
            .WhereIf(Status.HasValue, c => c.Status == Status)
            .WhereIf(!string.IsNullOrWhiteSpace(Description), c => c.Description == Description)
            .WhereIf(PermissionGroupId.HasValue, c => c.PermissionGroupId == PermissionGroupId)
            .WhereIf(Sequence.HasValue, c => c.Sequence == Sequence)
            .WhereIf(StartCreateDate.HasValue, c => c.CreateDate >= StartCreateDate)
            .WhereIf(EndCreateDate.HasValue, c => c.CreateDate < EndCreateDate.AsFilterEndDateTime(true))
            .WhereIf(CreateUserId.HasValue, c => c.CreateUserId == CreateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(CreateUserName), c => c.CreateUserName == CreateUserName)
            .WhereIf(StartUpdateDate.HasValue, c => c.UpdateDate >= StartUpdateDate)
            .WhereIf(EndUpdateDate.HasValue, c => c.UpdateDate < EndUpdateDate.AsFilterEndDateTime(true))
            .WhereIf(UpdateUserId.HasValue, c => c.UpdateUserId == UpdateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(UpdateUserName), c => c.UpdateUserName == UpdateUserName)
            .WhereIf(!string.IsNullOrWhiteSpace(MateKey), c => c.Name.Contains(MateKey) || c.Code.Contains(MateKey))
            // 角色&权限
            .InnerJoinIf<RolePermission>(bindingRoleQueryable != null, bindingRoleQueryable, (p, brp) => p.Id == brp.PermissionId)
            .LeftJoinIf<RolePermission>(excludeRoleQueryable != null, excludeRoleQueryable, (p, brp, exrp) => p.Id == exrp.PermissionId)
            .WhereIf(excludeRoleQueryable != null, (p, brp, exrp) => SixnetDbFunc.IsNull(exrp.PermissionId))
            .Distinct();

            return permissionQueryable;
        }

        #endregion
    }
}