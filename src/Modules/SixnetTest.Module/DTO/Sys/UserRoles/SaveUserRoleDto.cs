namespace SixnetTest.Module.DTO.Sys.UserRoles
{
    /// <summary>
    /// 用户角色筛选条件
    /// </summary>
    public class SaveUserRoleDto
    {
        #region Properties

        /// <summary>
        /// 用户角色
        /// </summary>
        public List<UserRoleDto> UserRoles { get; set; }

        #endregion
    }
}