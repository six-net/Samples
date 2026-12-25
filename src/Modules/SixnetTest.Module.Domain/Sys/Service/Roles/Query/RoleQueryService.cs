using Sixnet.Development.Domain.Service;
using Sixnet.Exceptions;
using Sixnet.Model;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Roles.Query
{
    /// <summary>
    /// 角色查询服务
    /// </summary>
    public class RoleQueryService : SixnetBaseQueryService<Role>, IRoleQueryService
    {
        #region 检查角色名是否存在

        /// <summary>
        /// 检查角色名是否存在
        /// </summary>
        /// <param name="parameter">检查参数</param>
        /// <returns></returns>
        public async Task<bool> ExistNameAsync(SixnetExistValueParameter<string, long> parameter)
        {
            SixnetThrower.ThrowArgNullIf(parameter == null, nameof(parameter));
            if (string.IsNullOrWhiteSpace(parameter.Value))
            {
                return true;
            }
            return await repository.AsQueryable()
                .Where(u => u.Name == parameter.Value && u.Id != parameter.CurrentId)
                .IncludeArchived()
                .AnyAsync().ConfigureAwait(false);
        }

        #endregion
    }
}