namespace SixnetTest.Module.Resources.Sys.Keys
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public static class UserResourceKeys
    {
        /// <summary>
        /// 用户名或密码错误
        /// </summary>
        public const string user_name_or_password_incorrect = nameof(user_name_or_password_incorrect);
        /// <summary>
        /// 用户已锁定
        /// </summary>
        public const string user_has_locked = nameof(user_has_locked);
        /// <summary>
        /// 用户已作废
        /// </summary>
        public const string user_has_invalid = nameof(user_has_invalid);
        /// <summary>
        /// 用户不允许使用该系统
        /// </summary>
        public const string user_not_allowed_use_terminal = nameof(user_not_allowed_use_terminal);
        /// <summary>
        /// 超级用户不允许被锁定
        /// </summary>
        public const string super_user_cannot_be_locked = nameof(super_user_cannot_be_locked);
        /// <summary>
        /// 登录名已存在
        /// </summary>
        public const string user_property_account_name_already_exists = nameof(user_property_account_name_already_exists);
        /// <summary>
        /// 用户当前密码错误
        /// </summary>
        public const string user_current_password_error = nameof(user_current_password_error);
        /// <summary>
        /// 新密码与当前密码相同
        /// </summary>
        public const string user_new_password_same_as_current = nameof(user_new_password_same_as_current);
    }
}
