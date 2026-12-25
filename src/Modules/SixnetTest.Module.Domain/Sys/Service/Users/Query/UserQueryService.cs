using Sixnet.Development.Domain.Service;
using Sixnet.Exceptions;
using Sixnet.Model;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Users.Query
{
    /// <summary>
    /// 用户查询服务
    /// </summary>
    public class UserQueryService : SixnetBaseQueryService<User>, IUserQueryService
    {
        #region 判断用户是否为超级用户

        /// <summary>
        /// 判断用户是否为超级用户
        /// </summary>
        /// <param name="userId">用户编号</param>
        /// <returns></returns>
        public async Task<bool> IsSuperUserAsync(long userId)
        {
            if (userId < 1)
            {
                return false;
            }
            return await repository.ExistsAsync(u => u.Id == userId && u.Super == true).ConfigureAwait(false);
        }

        #endregion

        #region 检查登录名是否存在

        /// <summary>
        /// 检查登录名是否存在
        /// </summary>
        /// <param name="parameter">检查参数</param>
        /// <returns></returns>
        public async Task<bool> ExistAccountNameAsync(SixnetExistValueParameter<string, long> parameter)
        {
            SixnetThrower.ThrowArgNullIf(parameter == null, nameof(parameter));
            if (string.IsNullOrWhiteSpace(parameter.Value))
            {
                return true;
            }
            return await repository.AsQueryable()
                .Where(u => u.AccountName == parameter.Value && u.Id != parameter.CurrentId)
                .IncludeArchived()
                .AnyAsync().ConfigureAwait(false);
        }

        #endregion
    }
}
