using Sixnet.Development.Domain.Service;
using SixnetTest.Module.Domain.Sys.Users;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Users.Command
{
    /// <summary>
    /// 用户业务服务
    /// </summary>
    public interface IUserCommandService : ISixnetCommandService<User>
    {
        #region 登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="parameter">登录参数</param>
        /// <returns></returns>
        Task<LoginResult> LoginAsync(LoginParameter parameter);

        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="parameter">修改密码参数</param>
        /// <returns></returns>
        Task UpdatePasswordAsync(UpdateUserPasswordParameter parameter);

        #endregion
    }
}
