using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Users
{
    /// <summary>
    /// 用户筛选信息
    /// </summary>
    public class UserFilter : SixnetPagingFilter
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 账户名
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string PersonName { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public UserStatus? Status { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        public UserType? Type { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public long? Version { get; set; }

        /// <summary>
        /// 包含超级系统管理圆账号
        /// </summary>
        public bool IncludeSuperUser { get; set; }

        /// <summary>
        /// 登录名/姓名关键字
        /// </summary>
        public string MateKey { get; set; }

        /// <summary>
        /// 排除已绑定角色编号
        /// </summary>
        public List<long> ExcludeRoleIds { get; set; }

        /// <summary>
        /// 绑定的角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            // 已绑定过的角色
            ISixnetQueryable<UserRole> bindingRoleQueryable = null;
            if (!RoleIds.IsNullOrEmpty())
            {
                bindingRoleQueryable = SixnetQuerier.Create<UserRole>(bur => RoleIds.Contains(bur.RoleId));
            }
            // 排除绑定的角色
            ISixnetQueryable<UserRole> excludeRoleQueryable = null;
            if (!ExcludeRoleIds.IsNullOrEmpty())
            {
                excludeRoleQueryable = SixnetQuerier.Create<UserRole>(exur => ExcludeRoleIds.Contains(exur.RoleId));
            }

            // 用户筛选
            var userQueryable = SixnetQuerier.Create<User>()
            .WhereIf(!Ids.IsNullOrEmpty(), u => Ids.Contains(u.Id))
            .WhereIf(!string.IsNullOrWhiteSpace(AccountName), u => u.AccountName.Contains(AccountName))
            .WhereIf(!string.IsNullOrWhiteSpace(PersonName), u => u.PersonName.Contains(PersonName))
            .WhereIf(!string.IsNullOrWhiteSpace(MateKey), u => u.AccountName.Contains(MateKey) || u.PersonName.Contains(MateKey))
            .WhereIf(!string.IsNullOrWhiteSpace(Mobile), u => u.Mobile.Contains(Mobile))
            .WhereIf(Status.HasValue, u => u.Status == Status)
            .WhereIf(Type.HasValue, u => u.Type == Type)
            .WhereIf(!IncludeSuperUser, u => u.Super == false)
            .InnerJoinIf<UserRole>(bindingRoleQueryable != null, bindingRoleQueryable, (u, bur) => u.Id == bur.UserId)
            .LeftJoinIf<UserRole>(excludeRoleQueryable != null, excludeRoleQueryable, (u, bur, exur) => u.Id == exur.UserId)
            .WhereIf(excludeRoleQueryable != null, (u, bur, exur) => SixnetDbFunc.IsNull(exur.UserId));

            return userQueryable;
        }
    }
}
