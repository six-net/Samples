using Sixnet.Development.Data;
using Sixnet.Development.Domain.Model;
using Sixnet.Development.Domain.Service;
using Sixnet.Development.Events;
using Sixnet.Development.Repository;
using Sixnet.Exceptions;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.Roles;
using SixnetTest.Module.Domain.Sys.Service.Roles.Query;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Events.Sys.Roles;
using SixnetTest.Module.Resources.Sys.Keys;

namespace SixnetTest.Module.Domain.Sys.Service.Roles.Command
{
    /// <summary>
    /// 角色业务服务
    /// </summary>
    public class RoleCommandService(IRoleQueryService roleQueryService) : SixnetBaseCommandService<Role>, IRoleCommandService
    {
        #region 保存角色

        /// <summary>
        /// 保存数据之前
        /// </summary>
        /// <param name="saveContext"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataBeforeAsync(SixnetSaveDataContext<Role> saveContext, Action<SixnetDataOperationOptions> configure = null)
        {
            var newData = saveContext.NewData;

            // 检查角色名是否存在
            var hasName = await roleQueryService.ExistNameAsync(new SixnetExistValueParameter<string, long>()
            {
                Value = newData.Name,
                CurrentId = newData.Id
            }).ConfigureAwait(false);
            SixnetThrower.ThrowAppExceptionIf(hasName, RoleResourceKeys.role_property_name_already_exists);
        }

        /// <summary>
        /// 保存数据之后
        /// </summary>
        /// <param name="saveContext"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataAfterAsync(SixnetSaveDataContext<Role> saveContext, Action<SixnetDataOperationOptions> configure = null)
        {
            var newRole = saveContext.NewData;
            var oldRole = saveContext.OldData;

            if (saveContext.IsUpdate)
            {
                // 发布更新角色事件
                await SixnetEventBus.PublishAsync(new RoleUpdatedEvent()
                {
                    NewRole = newRole,
                    OldRole = oldRole
                }).ConfigureAwait(false);
            }
        }

        #endregion
    }
}