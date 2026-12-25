namespace SixnetTest.Module.DTO.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限筛选条件
    /// </summary>
    public class SaveRolePermissionDto
    {
        #region Properties

        /// <summary>
        /// 角色权限
        /// </summary>
        public List<RolePermissionDto> RolePermissions { get; set; }

        #endregion
    }
}