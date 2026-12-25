namespace SixnetTest.Module.DTO.Sys.Users
{
    /// <summary>
    /// 登录用户信息
    /// </summary>
    public class LoginUserInfoDto
    {
        /// <summary>
        /// 用户角色
        /// </summary>
        public List<string> Roles { get; set; }

        /// <summary>
        /// 用户权限
        /// </summary>
        public List<string> Permissions { get; set; }

        /// <summary>
        /// 获取或设置用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 用户签名
        /// </summary>
        public string Sign { get; set; }

        /// <summary>
        /// 登录时间
        /// </summary>
        public DateTimeOffset LoginTime { get; set; }
    }
}
