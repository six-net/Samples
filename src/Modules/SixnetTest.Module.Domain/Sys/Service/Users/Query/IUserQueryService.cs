using Sixnet.Development.Domain.Service;
using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Domain.Sys.Users;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Users.Query
{
    /// <summary>
    /// 用户查询服务
    /// </summary>
    public interface IUserQueryService : ISixnetQueryService<User>
    {
        #region 判断用户是否为超级用户

        /// <summary>
        /// 判断用户是否为超级用户
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns></returns>
        Task<bool> IsSuperUserAsync(long userId);

        #endregion

        #region 检查登录名是否存在

        /// <summary>
        /// 检查登录名是否存在
        /// </summary>
        /// <param name="parameter">检查参数</param>
        /// <returns></returns>
        Task<bool> ExistAccountNameAsync(SixnetExistValueParameter<string, long> parameter);

        #endregion
    }
}
