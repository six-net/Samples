using SixnetTest.Module.Domain.Sys.Users;

namespace SixnetTest.Module.DTO.Sys.Users
{
    /// <summary>
    /// 修改用户密码参数
    /// </summary>
    public class UpdateUserPasswordDto : UpdateUserPasswordParameter
    {
    }

    /// <summary>
    /// 管理员修改密码
    /// </summary>
    public class UpdateUserPasswordByAdminDto
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 新密码
        /// </summary>
        public string NewPassword { get; set; }
    }

    /// <summary>
    /// 修改自己密码参数
    /// </summary>
    public class UpdateUserPasswordBySelfDto
    {
        /// <summary>
        /// 当前密码
        /// </summary>
        public string CurrentPassword { get; set; }

        /// <summary>
        /// 新密码
        /// </summary>
        public string NewPassword { get; set; }
    }
}
