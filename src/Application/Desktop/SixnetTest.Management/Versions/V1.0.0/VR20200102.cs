// "Company © 2025. All rights reserved."

using Sixnet;
using Sixnet.App;
using Sixnet.Code;
using Sixnet.Development.Data;
using Sixnet.Development.Data.Database;
using Sixnet.Development.Entity;
using Sixnet.Serialization.Json;
using SixnetTest.Api.Areas.Console.Controllers.Sys;
using SixnetTest.Constants.Permission;
using SixnetTest.Enumerations;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Management.Versions.V1._0._0
{
    public class VR20200102 : AppBaseDatabaseUpdateRecord<VR20200101>
    {
        public override Version Version { get; set; } = new Version(1, 0, 0);
        public override string Note { get; set; } = "初始化数据";
        public override long Id { get; set; } = 20200102;

        #region 执行更新

        /// <summary>
        /// 执行更新
        /// </summary>
        /// <returns></returns>
        protected override async Task ExecuteUpdateAsync()
        {
            // 刷新ID记录
            SixnetObjectIdHelper.InitAppObjectIds();
            // 创建默认用户
            await AddDefaultUsersAsync().ConfigureAwait(false);
            // 初始化权限
            await InitPermissionAsync().ConfigureAwait(false);
            // 初始化语言
            await InitLocalizationAsync().ConfigureAwait(false);
        }

        #endregion

        #region 默认用户

        /// <summary>
        /// 添加默认用户
        /// </summary>
        /// <returns></returns>
        async Task AddDefaultUsersAsync()
        {
            ReportMessage("创建默认用户");

            await InsertWhenNotExistAsync<User>(u => u.AccountName == "administrator", user =>
            {
                user.AccountName = "administrator";
                user.PersonName = "系统管理员";
                user.Password = User.EncryptPassword("123456", "administrator");
                user.Gender = Gender.Man;
                user.Phone = "136000000000";
                user.Mobile = "136000000000";
                user.Status = UserStatus.Running;
                user.Type = UserType.Management;
                user.AuthAppTerminal = 0;
                user.Super = true;
            }).ConfigureAwait(false);
        }

        #endregion

        #region 初始化权限

        /// <summary>
        /// 初始化权限
        /// </summary>
        /// <returns></returns>
        async Task InitPermissionAsync()
        {
            ReportMessage("初始化权限数据");

            #region 角色

            // 管理
            var pgRole = await AddPermissionGroupAsync(GetEntityPermissionGroupCode<Role>(), "角色管理", nameof(Role), 0);

            #region 角色基础功能

            // 角色基础信息组
            var pgRoleBasic = await AddPermissionGroupAsync($"{pgRole.Code}_BASIC", "基础信息", pgRole.FuncModuleCode, pgRole.Id);

            // 查看角色列表
            var permissionRoleBasicViewList = await AddPermissionAsync(RolePermissionCodes.ViewRoleList, "查看角色列表", pgRoleBasic.Id);

            // 查看角色详情
            var permissionRoleBasicViewDetail = await AddPermissionAsync(RolePermissionCodes.ViewRoleDetail, "查看角色详情", pgRoleBasic.Id);

            // 新增角色
            var permissionRoleBasicOpAdd = await AddPermissionAsync(RolePermissionCodes.AddRole, "新增角色", pgRoleBasic.Id);

            // 编辑角色
            var permissionRoleBasicOpEdit = await AddPermissionAsync(RolePermissionCodes.EditRole, "编辑角色", pgRoleBasic.Id);

            // 删除角色
            var permissionRoleBasicOpDelete = await AddPermissionAsync(RolePermissionCodes.DeleteRole, "删除角色", pgRoleBasic.Id);

            #endregion

            #region 角色账号管理

            // 角色账号组
            var pgRoleUser = await AddPermissionGroupAsync($"{pgRole.Code}_USER", "角色账号", pgRole.FuncModuleCode, pgRole.Id);

            // 查看角色账号列表
            var permissionRoleUserViewList = await AddPermissionAsync(RolePermissionCodes.ViewRoleUserList, "查看角色账号", pgRoleUser.Id);

            // 添加角色账号
            var permissionRoleUserOpAdd = await AddPermissionAsync(RolePermissionCodes.AddRoleUser, "添加角色账号", pgRoleUser.Id);

            // 移除角色账号
            var permissionRoleUserOpRemove = await AddPermissionAsync(RolePermissionCodes.RemoveRoleUser, "移除角色账号", pgRoleUser.Id);

            #endregion

            #region 角色权限管理

            // 角色权限组
            var pgRolePermission = await AddPermissionGroupAsync($"{pgRole.Code}_PERMISSION", "角色权限", pgRole.FuncModuleCode, pgRole.Id);

            // 查看角色权限
            var permissionRolePermissionViewList = await AddPermissionAsync(RolePermissionCodes.ViewRolePermissionList, "查看角色权限", pgRolePermission.Id);

            // 修改角色权限
            var permissionRolePermissionOpEdit = await AddPermissionAsync(RolePermissionCodes.EditRolePermission, "修改角色权限", pgRolePermission.Id);

            #endregion

            #endregion

            #region 账号

            // 账户管理分组
            var pgUser = await AddPermissionGroupAsync(GetEntityPermissionGroupCode<User>(), "账号管理", nameof(User), 0);

            #region 账号基本功能

            // 账号基本信息组
            var pgUserBasic = await AddPermissionGroupAsync($"{pgUser.Code}_BASIC", "基础信息", pgUser.FuncModuleCode, pgUser.Id);

            // 查看账号列表
            var permissionUserBasicViewList = await AddPermissionAsync(UserPermissionCodes.ViewUserList, "查看账号列表", pgUserBasic.Id);

            // 查看账号详情
            var permissionUserBasicViewDetail = await AddPermissionAsync(UserPermissionCodes.ViewUserDetail, "查看账号详情", pgUserBasic.Id);

            // 新增账号
            var permissionUserBasicOpAdd = await AddPermissionAsync(UserPermissionCodes.AddUser, "新增账号", pgUserBasic.Id);

            // 编辑账号
            var permissionUserBasicOpEdit = await AddPermissionAsync(UserPermissionCodes.EditUser, "编辑账号", pgUserBasic.Id);

            // 修改密码
            var permissionUserBasicOpChangePwd = await AddPermissionAsync(UserPermissionCodes.UpdateUserPassword, "修改密码", pgUserBasic.Id);

            // 修改自己的密码
            var permissionUserBasicOpChangeSelfPwd = await AddPermissionAsync(UserPermissionCodes.UpdateUserSelfPassword, "修改自己的密码", pgUserBasic.Id);

            // 删除账号
            var permissionUserBasicOpDelete = await AddPermissionAsync(UserPermissionCodes.DeleteUser, "删除账号", pgUserBasic.Id);

            #endregion

            #region 账号角色管理

            // 账号基本信息组
            var pgUserRole = await AddPermissionGroupAsync($"{pgUser.Code}_ROLE", "账号角色", pgUser.FuncModuleCode, pgUser.Id);

            // 查看账号角色
            var permissionUserRoleViewList = await AddPermissionAsync(UserPermissionCodes.ViewUserRoleList, "查看账号角色", pgUserRole.Id);

            // 修改账号角色
            var permissionUserRoleOpEdit = await AddPermissionAsync(UserPermissionCodes.EditUserRole, "修改账号角色", pgUserRole.Id);

            #endregion

            #endregion
        }

        #endregion

        #region 初始化语言数据

        /// <summary>
        /// 初始化语言数据
        /// </summary>
        /// <returns></returns>
        async Task InitLocalizationAsync()
        {
            ReportMessage("初始化语言资源");
            await DataClient.CreateTableAsync<SixnetLocalizationEntity>(new SixnetDataOperationOptions()
            {
                SplitTableBehavior = new SixnetSplitTableBehavior()
                {
                    SplitValues = ["zh", "en"]
                }
            });
            await ImportResourceFolderAsync("zh", Path.Combine(SixnetApp.RootPath, "Versions", "V1.0.0", "Resources", "Localization", "zh"));
        }

        #endregion
    }
}
