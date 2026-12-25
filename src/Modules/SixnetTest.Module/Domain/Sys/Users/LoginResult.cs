using Sixnet.Model;
using Sixnet.Serialization.Json;
using SixnetTest.Enumerations;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Resources.Sys.Keys;

namespace SixnetTest.Module.Domain.Sys.Users
{
    /// <summary>
    /// 登录结果
    /// </summary>
    public class LoginResult : ISixnetMappable
    {
        #region 属性

        /// <summary>
        /// 登录响应类型
        /// </summary>
        public LoginResponseType ResponseType { get; set; }

        /// <summary>
        /// 消息
        /// </summary>
        [SixnetLocalString]
        public string Message { get; set; }

        /// <summary>
        /// 用户信息
        /// </summary>
        public User User { get; set; }

        /// <summary>
        /// 登录终端
        /// </summary>
        public AppTerminal Terminal { get; set; }

        /// <summary>
        /// 允许失败的次数
        /// </summary>
        public int MaxAllowFailNum { get; set; }

        /// <summary>
        /// 已失败的次数
        /// </summary>
        public int HasFailedNum { get; set; }

        #endregion

        #region 方法

        /// <summary>
        /// 是否登录成功
        /// </summary>
        /// <returns></returns>
        public bool IsSuccess()
        {
            return ResponseType == LoginResponseType.Success;
        }

        /// <summary>
        /// 返回用户名或密码错误登录结果
        /// </summary>
        /// <returns></returns>
        public static LoginResult UserNameOrPasswordIncorrect()
        {
            return new LoginResult()
            {
                ResponseType = LoginResponseType.UserNameOrPasswordIncorrect,
                Message = UserResourceKeys.user_name_or_password_incorrect
            };
        }

        /// <summary>
        /// 返回用户已锁定登录结果
        /// </summary>
        /// <returns></returns>
        public static LoginResult UserLocked()
        {
            return new LoginResult()
            {
                ResponseType = LoginResponseType.Locked,
                Message = UserResourceKeys.user_has_locked
            };
        }

        /// <summary>
        /// 返回用户账户已作废登录结果
        /// </summary>
        /// <returns></returns>
        public static LoginResult UserInvalid()
        {
            return new LoginResult()
            {
                ResponseType = LoginResponseType.Invalid,
                Message = UserResourceKeys.user_has_invalid
            };
        }

        /// <summary>
        /// 未授权的终端
        /// </summary>
        /// <returns></returns>
        public static LoginResult NoneAuthTerminal()
        {
            return new LoginResult()
            {
                ResponseType = LoginResponseType.NoneAuthTerminal,
                Message = UserResourceKeys.user_not_allowed_use_terminal
            };
        }

        /// <summary>
        /// 返回登录成功结果
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public static LoginResult Success(User user)
        {
            return new LoginResult()
            {
                ResponseType = LoginResponseType.Success,
                User = user
            };
        }

        #endregion
    }
}
