using Sixnet.Serialization.Json;
using Sixnet.Validation;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.Permissions
{
    /// <summary>
    /// 权限
    /// </summary>
    public class PermissionDto : Permission
    {
        #region Properties

        /// <summary>
        /// 状态名称
        /// </summary>
        [SixnetLocalString]
        public string StatusText => Status.GetEnumName();

        /// <summary>
        /// 显示名称
        /// </summary>
        public string DisplayName => Name.Localize();

        #endregion

        #region Methods
        /// <summary>
        /// 获取验证规则
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, List<SixnetAsyncValidatorRule>> GetAsyncValidatorRules()
        {
            return new Dictionary<string, List<SixnetAsyncValidatorRule>>(0);
        }
        #endregion
    }
}