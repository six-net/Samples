using Sixnet.Model;
using Sixnet.Validation;
using SixnetTest.Enumerations;

namespace SixnetTest.Module.Domain.Sys.Users
{
    /// <summary>
    /// 用户登录参数
    /// </summary>
    public class LoginParameter : ISixnetConfigurable, ISixnetMappable
    {
        #region 属性

        /// <summary>
        /// 账户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 登录密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 登录终端
        /// </summary>
        public AppTerminal AppTerminal { get; set; }

        #endregion

        #region 方法

        /// <summary>
        /// 模型配置
        /// </summary>
        public void Configure()
        {
            SixnetValidations.For<LoginParameter>(c => c.UserName)
                .Required();
            SixnetValidations.For<LoginParameter>(c => c.Password)
                .Required();
        }

        #endregion
    }
}
