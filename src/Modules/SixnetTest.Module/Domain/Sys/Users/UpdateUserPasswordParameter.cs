using Sixnet.Model;

namespace SixnetTest.Module.Domain.Sys.Users
{
    /// <summary>
    /// 修改用户密码参数
    /// </summary>
    public class UpdateUserPasswordParameter : ISixnetMappable
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 是否检查当前密码
        /// </summary>
        public bool CheckCurrent { get; set; }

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
