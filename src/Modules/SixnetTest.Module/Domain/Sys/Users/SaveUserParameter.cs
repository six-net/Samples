using Sixnet.Development.Domain.Model;
using Sixnet.Model;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Users
{
    /// <summary>
    /// 用户筛选条件
    /// </summary>
    public class SaveUserParameter : SixnetSaveDataInfo<User>
    {
        /// <summary>
        /// 地址
        /// </summary>
        public Address Address { get; set; }
    }
}