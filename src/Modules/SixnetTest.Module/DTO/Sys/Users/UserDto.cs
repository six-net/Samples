using Sixnet.Development.Association;
using Sixnet.Serialization.Json;
using Sixnet.Validation;
using SixnetTest.Enumerations;
using SixnetTest.Module.DTO.Sys.Addresses;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.DTO.Sys.Users
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserDto : User
    {
        #region Properties

        /// <summary>
        /// 地址信息
        /// </summary>
        [SixnetAssociating([nameof(AddressId)])]
        public AddressDto Address { get; set; }

        /// <summary>
        /// 状态显示值
        /// </summary>
        [SixnetLocalString]
        public string StatusText => Status.GetEnumName();

        /// <summary>
        /// 性别显示值
        /// </summary>
        [SixnetLocalString]
        public string GenderText => Gender.GetEnumName();

        /// <summary>
        /// 用户类型显示值
        /// </summary>
        [SixnetLocalString]
        public string TypeText => Type.GetEnumName();

        #endregion

        #region Methods

        /// <summary>
        /// 获取前端验证规则
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, List<SixnetAsyncValidatorRule>> GetAsyncValidatorRules()
        {
            return SixnetValidations.GetAsyncValidatorRules<UserDto>()
            .Union(SixnetValidations.GetAsyncValidatorRules<AddressDto>(false, nameof(Address)))
            .ToDictionary(c => c.Key, c => c.Value);
        }

        #endregion
    }
}