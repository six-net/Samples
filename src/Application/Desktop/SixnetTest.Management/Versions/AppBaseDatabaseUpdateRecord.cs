using Microsoft.Extensions.Configuration;
using Sixnet;
using Sixnet.Development.Data.Database;
using Sixnet.Development.Entity;
using Sixnet.Development.Repository;
using Sixnet.Exceptions;
using Sixnet.Web.Mvc.Controllers;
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
