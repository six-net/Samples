using Sixnet.Validation;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.UserRoles
{
    /// <summary>
    /// 用户角色
    /// </summary>
    public class UserRoleDto : UserRole
    {
        #region Properties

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