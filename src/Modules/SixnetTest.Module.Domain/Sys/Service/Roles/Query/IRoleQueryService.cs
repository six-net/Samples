using Sixnet.Development.Domain.Service;
using Sixnet.Model;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Roles.Query
{
    /// <summary>
    /// 角色查询服务
    /// </summary>
    public interface IRoleQueryService : ISixnetQueryService<Role>
    {
        #region 检查角色名是否存在

        /// <summary>
        /// 检查角色名是否存在
        /// </summary>
        /// <param name="parameter">检查参数</param>
        /// <returns></returns>
        Task<bool> ExistNameAsync(SixnetExistValueParameter<string, long> parameter);

        #endregion
    }
}