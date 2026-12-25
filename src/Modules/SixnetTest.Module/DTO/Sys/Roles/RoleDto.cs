using Sixnet.Serialization.Json;
using Sixnet.Validation;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.Roles
{
    /// <summary>
    /// 角色
    /// </summary>
    public class RoleDto : Role
    {
        #region Properties

        /// <summary>
        /// 状态名称
        /// </summary>
        [SixnetLocalString]
        public string StatusText => Status.GetEnumName();

        #endregion

        #region Methods
        /// <summary>
        /// 获取验证规则
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, List<SixnetAsyncValidatorRule>> GetAsyncValidatorRules()
        {
            return SixnetValidations.GetAsyncValidatorRules<RoleDto>();
        }
        #endregion
    }
}