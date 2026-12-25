using Sixnet.Validation;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.RolePermissions
{
    /// <summary>
    /// 角色权限
    /// </summary>
    public class RolePermissionDto : RolePermission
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