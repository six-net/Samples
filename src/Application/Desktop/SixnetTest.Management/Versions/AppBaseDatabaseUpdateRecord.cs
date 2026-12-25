using System.Linq.Expressions;
using System.Resources;
using Microsoft.Extensions.Configuration;
using Sixnet;
using Sixnet.DependencyInjection;
using Sixnet.Development.Data.Database;
using Sixnet.Development.Entity;
using Sixnet.Development.Repository;
using Sixnet.Exceptions;
using Sixnet.Expressions.Linq;
using Sixnet.Web.Mvc.Controllers;
using SixnetTest.Enumerations;
using SixnetTest.Module.Domain.Sys.PermissionActions;
using SixnetTest.Module.Domain.Sys.Service.PermissionActions.Command;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Management.Versions
{
    public abstract class AppBaseDatabaseUpdateRecord<T> : SixnetBaseDatabaseUpdateRecord<T> where T : ISixnetDatabaseUpdateRecord
    {
        static AppBaseDatabaseUpdateRecord()
        {
            SystemUserDisplayName = SystemUserName = "系统管理员";
            SystemUserId = 0;
        }

        protected override Task ExecuteRollbackAsync()
        {
            return Task.CompletedTask;
        }

        /// <summary>
        /// 给权限分配授权操作
        /// </summary>
        /// <typeparam name="TController"></typeparam>
        /// <param name="permissionCode"></param>
        /// <param name="memberExpression"></param>
        /// <returns></returns>
        protected async Task AssignActionForPermissionAsync<TController>(string permissionCode, Func<List<string>> actionConfigure)
        {
            var actions = actionConfigure?.Invoke();
            if (!actions.IsNullOrEmpty())
            {
                var actionFullCodes = actions.Select(c => $"{typeof(TController).FullName}.{c}");
                await AssignActionForPermissionAsync(permissionCode, actionFullCodes.ToArray());
            }
        }

        /// <summary>
        /// 给权限分配授权操作
        /// </summary>
        /// <typeparam name="TController"></typeparam>
        /// <param name="permissionId"></param>
        /// <param name="memberExpression"></param>
        /// <returns></returns>
        protected async Task AssignActionForPermissionAsync<TController>(long permissionId, Func<TController, List<string>> actionConfigure)
        {
            var actions = actionConfigure?.Invoke(default);
            if (!actions.IsNullOrEmpty())
            {
                var actionFullCodes = actions.Select(c => $"{typeof(TController).FullName}.{c}");
                await AssignActionForPermissionAsync(permissionId, actionFullCodes.ToArray());
            }
        }

        /// <summary>
        /// 给权限分配授权操作
        /// </summary>
        /// <param name="permissionCode"></param>
        /// <param name="actionFullCodes"></param>
        protected async Task AssignActionForPermissionAsync(string permissionCode, params string[] actionFullCodes)
        {
            if (string.IsNullOrWhiteSpace(permissionCode) || actionFullCodes.IsNullOrEmpty())
            {
                return;
            }
            // permission
            var permission = await GetAsync<Permission>(p => p.Code == permissionCode);
            SixnetThrower.ThrowAppExceptionIf(permission == null, "未找到权限信息");

            await AssignActionForPermissionAsync(permission.Id, actionFullCodes);
        }

        /// <summary>
        /// 给权限分配授权操作
        /// </summary>
        /// <param name="permissionCode"></param>
        /// <param name="actionFullCodes"></param>
        protected async Task AssignActionForPermissionAsync(long permissionId, params string[] actionFullCodes)
        {
            if (permissionId < 1 || actionFullCodes.IsNullOrEmpty())
            {
                return;
            }

            // actions
            var authActions = await GetListAsync<AuthAction>(c => actionFullCodes.Contains(c.FullCode));
            if (authActions.IsNullOrEmpty())
            {
                return;
            }

            var permissionActionService = SixnetApp.GetInstance<IPermissionActionCommandService>();
            await permissionActionService.AssignAsync(new AssignActionForPermissionParameter()
            {
                ChangeMethod = RelationDataChangeMethod.Increment,
                AuthActionIds = authActions.Select(c => c.Id).ToList(),
                PermissionId = permissionId
            });
        }

        /// <summary>
        /// 给权限分配授权操作
        /// </summary>
        /// <typeparam name="TController"></typeparam>
        /// <param name="permissionCode"></param>
        /// <param name="memberExpression"></param>
        /// <returns></returns>
        protected async Task UnassignActionForPermissionAsync<TController>(string permissionCode, Expression<Func<TController, object>> memberExpression)
        {
            var memberFields = SixnetExpressionHelper.GetDataFields(memberExpression);
            if (!memberFields.IsNullOrEmpty())
            {
                var actionFullCodes = memberFields.Select(c => $"{typeof(TController).FullName}.{c.PropertyName}");
                await UnassignActionForPermissionAsync(permissionCode, actionFullCodes.ToArray());
            }
        }

        /// <summary>
        /// 解除权限分配的授权操作
        /// </summary>
        /// <param name="permissionCode"></param>
        /// <param name="actionFullCodes"></param>
        protected async Task UnassignActionForPermissionAsync(string permissionCode, params string[] actionFullCodes)
        {
            if (string.IsNullOrWhiteSpace(permissionCode) || actionFullCodes.IsNullOrEmpty())
            {
                return;
            }
            // permission
            var permission = await GetAsync<Permission>(p => p.Code == permissionCode);
            SixnetThrower.ThrowAppExceptionIf(permission == null, "未找到权限信息");

            // actions
            var authActions = await GetListAsync<AuthAction>(c => actionFullCodes.Contains(c.FullCode));
            if (authActions.IsNullOrEmpty())
            {
                return;
            }

            var permissionActionService = SixnetApp.GetInstance<IPermissionActionCommandService>();
            await permissionActionService.UnassignAsync(authActions.Select(c => new PermissionAction()
            {
                PermissionId = permission.Id,
                AuthActionId = c.Id
            }));
        }

        /// <summary>
        /// 添加权限分组
        /// </summary>
        /// <param name="groupCode">分组编码</param>
        /// <param name="groupName">分组名称</param>
        /// <param name="parentGroupId">上级分组编号</param>
        /// <returns></returns>
        protected async Task<PermissionGroup> AddPermissionGroupAsync(string groupCode, string groupName, string funcModuleCode, long parentGroupId)
        {
            return await InsertWhenNotExistAsync<PermissionGroup>(pg => pg.Code == groupCode, pg =>
            {
                pg.Code = groupCode;
                pg.Name = groupName;
                pg.FuncModuleCode = funcModuleCode;
                pg.ParentId = parentGroupId;
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// 添加权限分组
        /// </summary>
        /// <param name="groupCode">分组编码</param>
        /// <param name="groupName">分组名称</param>
        /// <param name="parentGroupId">上级分组编号</param>
        /// <returns></returns>
        protected async Task<PermissionGroup> AddPermissionGroupAsync(string groupCode, string groupName, string parentGroupCode)
        {
            // 获取父级分组
            var parentGroup = await GetAsync<PermissionGroup>(c => c.Code == parentGroupCode);
            SixnetThrower.ThrowAppExceptionIf(parentGroup == null, $"没找到父级权限分组:{parentGroupCode}");

            return await AddPermissionGroupAsync(groupCode, groupName, parentGroup.FuncModuleCode, parentGroup.Id).ConfigureAwait(false);
        }

        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permissionCode">权限码</param>
        /// <param name="permissionName">权限名称</param>
        /// <param name="permissionGroupId">权限分组</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        protected async Task<Permission> AddPermissionAsync(string permissionCode, string permissionName, long permissionGroupId, PermissionStatus status = PermissionStatus.Enable)
        {
            return await InsertWhenNotExistAsync<Permission>(p => p.Code == permissionCode, p =>
            {
                p.Code = permissionCode;
                p.Name = permissionName;
                p.Status = status;
                p.PermissionGroupId = permissionGroupId;
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// 添加权限
        /// </summary>
        /// <param name="permissionCode">权限码</param>
        /// <param name="permissionName">权限名称</param>
        /// <param name="permissionGroupCode">权限分组编码</param>
        /// <param name="status">状态</param>
        /// <returns></returns>
        protected async Task<Permission> AddPermissionAsync(string permissionCode, string permissionName, string permissionGroupCode, PermissionStatus status = PermissionStatus.Enable)
        {
            // 获取权限分组
            var parentGroup = await GetAsync<PermissionGroup>(c => c.Code == permissionGroupCode);
            SixnetThrower.ThrowAppExceptionIf(parentGroup == null, $"没找到权限分组:{permissionGroupCode}");

            return await AddPermissionAsync(permissionCode, permissionName, parentGroup.Id, status).ConfigureAwait(false);
        }

        /// <summary>
        /// 添加菜单
        /// </summary>
        /// <returns></returns>
        protected async Task<Menu> AddMenuAsync(Action<Menu> configure, string permissionCode = "", string parentMenuName = "")
        {
            long? parentMenuId = null;
            if (!string.IsNullOrWhiteSpace(parentMenuName))
            {
                var parentMenu = await GetAsync<Menu>(c => c.Name == parentMenuName);
                SixnetThrower.ThrowAppExceptionIf(parentMenu == null, $"未找到菜单:{parentMenuName}");
                parentMenuId = parentMenu.Id;
            }
            long? permissionId = null;
            if (!string.IsNullOrWhiteSpace(permissionCode))
            {
                var permission = await GetAsync<Permission>(p => p.Code == permissionCode);
                SixnetThrower.ThrowAppExceptionIf(permission == null, $"未找到权限:{permissionCode}");
                permissionId = permission.Id;
            }

            var menu = GetEntityInstance<Menu>(m =>
            {
                m.ParentMenuId = parentMenuId;
                m.PermissionId = permissionId;
                configure?.Invoke(m);
            });

            return await InsertWhenNotExistAsync(m => m.Name == menu.Name, menu).ConfigureAwait(false);
        }

        /// <summary>
        /// 添加授权操作
        /// </summary>
        /// <typeparam name="TController"></typeparam>
        /// <returns></returns>
        protected async Task AddAuthActionAsync<TController>(Func<TController, List<string>> actionConfigure)
        {
            var controllerAllActionDict = ControllerActionDescriptorHelper.GetControllerAuthActionInfos<TController>()?.ToDictionary(c => c.FullName, c => c);
            if (controllerAllActionDict.IsNullOrEmpty())
            {
                ReportMessage($"{typeof(TController).FullName}未解析出任何Action");
                return;
            }
            var actions = actionConfigure?.Invoke(default);
            if (!actions.IsNullOrEmpty())
            {
                var authActionRepository = SixnetApp.GetInstance<ISixnetRepository<AuthAction>>();
                var actionFullCodes = actions.Select(c => $"{typeof(TController).FullName}.{c}");
                var currentActionFullCodes = (await authActionRepository.GetListAsync(c => actionFullCodes.Contains(c.FullCode)))
                    .Select(c => c.FullCode);
                var newActionFullCodes = actionFullCodes.Except(currentActionFullCodes).Distinct().ToList();
                if (!newActionFullCodes.IsNullOrEmpty())
                {
                    var newAuthActions = newActionFullCodes.Select(c =>
                    {
                        controllerAllActionDict.TryGetValue(c, out var actionInfo);
                        SixnetThrower.ThrowAppExceptionIf(actionInfo == null, $"未解析出{c}的信息");

                        var newAction = new AuthAction()
                        {
                            FullCode = c,
                            Namespace = actionInfo.Namespace,
                            Controller = actionInfo.ControllerName,
                            Action = actionInfo.ActionName,
                            ControllerComment = actionInfo.ControllerSummary,
                            ActionComment = actionInfo.ActionSummary,
                            Route = actionInfo.Route,
                            Method = ""
                        };

                        return newAction;
                    });

                    await authActionRepository.AddAsync(newAuthActions).ConfigureAwait(false);
                }
            }
        }

        /// <summary>
        /// 根据Entity获取权限组编码
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <returns></returns>
        protected string GetEntityPermissionGroupCode<TEntity>()
        {
            return typeof(TEntity).Name.LSplit("Entity")[0].ToUpper();
        }

        /// <summary>
        /// 添加本地化资源
        /// </summary>
        /// <param name="culture">Culture name</param>
        /// <param name="code">Code</param>
        /// <param name="text">Text</param>
        /// <returns></returns>
        protected async Task AddOrUpdateResourceAsync(string culture, string code, string text, string description = "")
        {
            if (string.IsNullOrWhiteSpace(culture) || string.IsNullOrWhiteSpace(code))
            {
                return;
            }
            var splitBehavior = new SixnetSplitTableBehavior()
            {
                SplitValues = [culture]
            };
            var currentData = await GetAsync<SixnetLocalizationEntity>(c => c.Code == code, optionsConfigure: options =>
            {
                options.SplitTableBehavior = splitBehavior;
            });
            if (currentData == null)
            {
                await InsertAsync(new SixnetLocalizationEntity()
                {
                    Code = code,
                    Text = text,
                    Description = description,
                }, options =>
                {
                    options.SplitTableBehavior = splitBehavior;
                });
            }
            else
            {
                await UpdateAsync<SixnetLocalizationEntity>(c => c.Text == text, c => c.Code == code, optionsConfigure: options =>
                {
                    options.SplitTableBehavior = splitBehavior;
                });
            }
        }

        /// <summary>
        /// 导入本地化资源
        /// </summary>
        /// <param name="culture">Culture name</param>
        /// <param name="cultureResourcePath">资源路径</param>
        /// <returns></returns>
        protected async Task ImportResourceFolderAsync(string culture, string resourceFolderPath)
        {
            if (string.IsNullOrWhiteSpace(culture)
                || string.IsNullOrWhiteSpace(resourceFolderPath)
                || !Directory.Exists(resourceFolderPath))
            {
                return;
            }
            var resourceFiles = Directory.GetFiles(resourceFolderPath, "*.json");
            if (resourceFiles.IsNullOrEmpty())
            {
                return;
            }
            foreach (var resourceFile in resourceFiles)
            {
                await ImportResourceFileAsync(culture, resourceFile);
            }
        }

        /// <summary>
        /// 导入本地化资源
        /// </summary>
        /// <param name="culture"></param>
        /// <param name="resourceFilePath"></param>
        /// <returns></returns>
        protected async Task ImportResourceFileAsync(string culture, string resourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(culture)
            || string.IsNullOrWhiteSpace(resourceFilePath)
            || !File.Exists(resourceFilePath))
            {
                return;
            }
            var fileResources = new ConfigurationBuilder()
                .AddJsonFile(resourceFilePath, optional: true, reloadOnChange: false)
                .Build().AsEnumerable();

            foreach (var fileResource in fileResources)
            {
                await AddOrUpdateResourceAsync(culture, fileResource.Key, fileResource.Value ?? string.Empty, fileResource.Value ?? string.Empty);
            }
        }

        /// <summary>
        /// 删除本地化资源
        /// </summary>
        /// <param name="codes"></param>
        /// <returns></returns>
        protected async Task DeleteResourceAsync(params string[] codes)
        {
            if (codes.IsNullOrEmpty())
            {
                return;
            }
            await DeleteAsync<SixnetLocalizationEntity>(c => codes.Contains(c.Code));
        }
    }
}
