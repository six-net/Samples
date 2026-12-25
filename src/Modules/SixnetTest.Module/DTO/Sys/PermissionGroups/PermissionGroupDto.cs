using Sixnet.Validation;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.PermissionGroups
{
    /// <summary>
    /// 权限分组
    /// </summary>
    public class PermissionGroupDto : PermissionGroup
    {
        #region Properties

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
            return SixnetValidations.GetAsyncValidatorRules<PermissionGroupDto>();
        }
        #endregion
    }
}