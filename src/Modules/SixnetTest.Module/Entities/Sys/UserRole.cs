using Sixnet.Development.Entity;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 用户角色
    /// </summary>
    [SixnetEntity(TableName = "Sys_UserRole", Module = "Sys", Description = "用户角色")]
    public class UserRole : SixnetBaseEntity<UserRole>
    {
        #region Properties

        /// <summary>
        /// 用户编号
        /// </summary>
        [SixnetEntityField(Description = "用户编号", DbRole = SixnetFieldRole.PrimaryKey)]
        [SixnetEntityRelationField(typeof(User), nameof(User.Id), SixnetRelationBehavior.CascadingDelete)]
        public long UserId { get; set; }

        /// <summary>
        /// 角色编号
        /// </summary>
        [SixnetEntityField(Description = "角色编号", DbRole = SixnetFieldRole.PrimaryKey)]
        [SixnetEntityRelationField(typeof(Role), nameof(Role.Id), SixnetRelationBehavior.CascadingDelete)]
        public long RoleId { get; set; }

        #endregion
    }
}