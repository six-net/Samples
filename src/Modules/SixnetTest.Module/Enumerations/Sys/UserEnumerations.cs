namespace SixnetTest.Module.Enumerations.Sys
{
    #region 用户类型

    /// <summary>
    /// 用户类型
    /// </summary>
    [Flags]
    public enum UserType
    {
        /// <summary>
        /// 管理账号
        /// </summary>
        Management = 2,
        /// <summary>
        /// 客户账号
        /// </summary>
        Customer = 4
    }

    #endregion

    #region 用户状态

    /// <summary>
    /// 用户状态
    /// </summary>
    public enum UserStatus
    {
        /// <summary>
        /// 运行中
        /// </summary>
        Running = 100,
        /// <summary>
        /// 已锁定
        /// </summary>
        Locked = 110,
        ///// <summary>
        ///// 已作废
        ///// </summary>
        //Invalid = 200
    }

    #endregion

    #region 登录响应类型

    /// <summary>
    /// 登录响应类型
    /// </summary>
    public enum LoginResponseType
    {
        /// <summary>
        /// 登录成功
        /// </summary>
        Success = 200,
        /// <summary>
        /// 账户已锁定
        /// </summary>
        Locked = 210,
        /// <summary>
        /// 用户名或密码错误
        /// </summary>
        UserNameOrPasswordIncorrect = 220,
        /// <summary>
        /// 账户已作废
        /// </summary>
        Invalid = 230,
        /// <summary>
        /// 终端不允许使用
        /// </summary>
        NoneAuthTerminal = 240
    }

    #endregion
}
