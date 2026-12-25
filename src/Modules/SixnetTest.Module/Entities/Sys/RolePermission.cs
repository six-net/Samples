using Sixnet.Development.Entity;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 角色权限
    /// </summary>
    [SixnetEntity(TableName = "Sys_RolePermission", Module = "Sys", Description = "角色权限")]
    public class RolePermission : SixnetBaseEntity<RolePermission>
    {
        #region Properties

        /// <summary>
        /// 角色编号
        /// </summary>
        [SixnetEntityField(Description = "角色编号", DbRole = SixnetFieldRole.PrimaryKey)]
        [SixnetEntityRelationField(typeof(Role), nameof(Role.Id), SixnetRelationBehavior.CascadingDelete)]
        public long RoleId { get; set; }

        /// <summary>
        /// 权限编号
        /// </summary>
        [SixnetEntityField(Description = "权限编号", DbRole = SixnetFieldRole.PrimaryKey)]
        [SixnetEntityRelationField(typeof(Permission), nameof(Permission.Id), SixnetRelationBehavior.CascadingDelete)]
        public long PermissionId { get; set; }

        #endregion
    }
}