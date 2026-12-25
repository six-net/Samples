using Sixnet.Development.Entity;
using Sixnet.Model;
using Sixnet.Validation;
using SixnetTest.Enumerations;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 用户
    /// </summary>
    [SixnetEntity(TableName = "Sys_User", Module = "Sys", Description = "用户", Style = SixnetEntityStyle.SeparateVersioning)]
    public class User : SixnetVersioningArchiveableAutoIdCreateUpdateDateEntity<long, User>
    {
        #region Properties

        /// <summary>
        /// 账户名
        /// </summary>
        [SixnetEntityField(Description = "账户名", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 50
            , Behavior = SixnetFieldBehavior.NotUpdate, Validators = [SixnetValidatorType.Required])]
        public string AccountName { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [SixnetEntityField(Description = "姓名", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 200)]
        public string PersonName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        [SixnetEntityField(Description = "密码", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 200
            , Behavior = SixnetFieldBehavior.NotUpdate)]
        public string Password { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        [SixnetEntityField(Description = "性别", DbFeature = SixnetFieldDbFeature.NotNull)]
        public Gender Gender { get; set; }

        /// <summary>
        /// 电话
        /// </summary>
        [SixnetEntityField(Description = "电话", DbLength = 30)]
        public string Phone { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        [SixnetEntityField(Description = "手机号码", DbLength = 50)]
        public string Mobile { get; set; }

        /// <summary>
        /// 地址编号
        /// </summary>
        [SixnetEntityField(Description = "地址编号")]
        public long? AddressId { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SixnetEntityField(Description = "状态", DbFeature = SixnetFieldDbFeature.NotNull)]
        public UserStatus Status { get; set; }

        /// <summary>
        /// 类型
        /// </summary>
        [SixnetEntityField(Description = "类型", DbFeature = SixnetFieldDbFeature.NotNull)]
        public UserType Type { get; set; }

        /// <summary>
        /// 授权的应用终端
        /// </summary>
        [SixnetEntityField(Description = "授权的应用终端", DbFeature = SixnetFieldDbFeature.NotNull)]
        public AppTerminal AuthAppTerminal { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        [SixnetEntityField(Description = "头像", DbLength = 500)]
        public string Avatar { get; set; }

        /// <summary>
        /// 超级用户
        /// </summary>
        [SixnetEntityField(Description = "超级用户", DbFeature = SixnetFieldDbFeature.NotNull, Behavior = SixnetFieldBehavior.NotUpdate)]
        public bool Super { get; set; }

        /// <summary>
        /// 验证失败次数
        /// </summary>
        [SixnetEntityField(Description = "验证失败次数", DbFeature = SixnetFieldDbFeature.NotNull)]
        public int AuthFailNum { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 验证用户是否允许使用指定终端
        /// </summary>
        /// <param name="terminal">应用终端</param>
        /// <returns></returns>
        public bool AllowTerminal(AppTerminal terminal)
        {
            return terminal > 0 && (AuthAppTerminal & terminal) == terminal;
        }

        /// <summary>
        /// 加密密码
        /// </summary>
        /// <param name="password">原始密码</param>
        /// <param name="accountName">登录名</param>
        /// <returns></returns>
        public static string EncryptPassword(string password, string accountName)
        {
            return password.MD5(accountName.GetSHA256());
        }

        #endregion
    }
}