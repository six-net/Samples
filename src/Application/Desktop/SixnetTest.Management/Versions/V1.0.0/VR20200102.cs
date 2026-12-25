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
            // 初始化授权操作
            await InitAuthActionAsync().ConfigureAwait(false);
            // 初始化权限
            await InitPermissionAsync().ConfigureAwait(false);
            // 初始化菜单
            await InitMenusAsync().ConfigureAwait(false);
            // 初始化地区
            await InitRegionsAsync().ConfigureAwait(false);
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

            await InsertWhenNotExistAsync<User>(u => u.AccountName == "snt_administrator", user =>
            {
                user.AccountName = "snt_administrator";
                user.PersonName = "系统管理员";
                user.Password = User.EncryptPassword("snt_administrator", "snt_administrator");
                user.Gender = Gender.Man;
                user.Phone = "13661421412";
                user.Mobile = "13661421412";
                user.Status = UserStatus.Running;
                user.Type = UserType.Management;
                user.AuthAppTerminal = 0;
                user.Super = true;
            }).ConfigureAwait(false);
        }

        #endregion

        #region 初始化操作

        /// <summary>
        /// 初始化授权操作
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        async Task InitAuthActionAsync()
        {
            ReportMessage("初始化授权操作数据");
            await AddAuthActionAsync<PermissionGroupController>(_ => new List<string>()
            { nameof(PermissionGroupController.DisablePermissionGroupAsync),
              nameof(PermissionGroupController.EnablePermissionGroupAsync),
              nameof(PermissionGroupController.GetCascadingPermissionGroupsAsync),
              nameof(PermissionGroupController.GetPermissionGroupsAsync),
            });
            await AddAuthActionAsync<RoleController>(_ => new List<string>()
            { nameof(RoleController.DeleteRoleAsync),
              nameof(RoleController.ExistRoleNameAsync),
              nameof(RoleController.GetCascadingRolesAsync),
              nameof(RoleController.GetRoleDetailAsync),
              nameof(RoleController.GetRolePagingAsync),
              nameof(RoleController.SaveRoleAsync),
            });
            await AddAuthActionAsync<RolePermissionController>(_ => new List<string>()
            { nameof(RolePermissionController.AssignPermissionForRoleAsync),
              nameof(RolePermissionController.AssignRoleForPermissionAsync),
              nameof(RolePermissionController.GetRolePermissionsAsync),
              nameof(RolePermissionController.UnassignRolePermissionAsync),
            });
            await AddAuthActionAsync<SettingController>(_ => new List<string>()
            { nameof(SettingController.GetSystemBizSettingsAsync),
              nameof(SettingController.SaveSystemBizSettingsAsync),
            });
            await AddAuthActionAsync<SystemInfoController>(_ => new List<string>()
            { nameof(SystemInfoController.GetSystemInfoAsync),
              nameof(SystemInfoController.SaveSystemInfoAsync),
            });
            await AddAuthActionAsync<UserController>(_ => new List<string>()
            { nameof(UserController.DeleteUserAsync),
              nameof(UserController.ExistAccountNameAsync),
              nameof(UserController.GetUserDetailAsync),
              nameof(UserController.GetUserPagingAsync),
              nameof(UserController.SaveUserAsync),
              nameof(UserController.UpdatePasswordAsync),
              nameof(UserController.UpdateSelfPasswordAsync),
            });
            await AddAuthActionAsync<UserRoleController>(_ => new List<string>()
            { nameof(UserRoleController.AssignRoleForUserAsync),
              nameof(UserRoleController.AssignUserForRoleAsync),
              nameof(UserRoleController.GetUserRolesAsync),
              nameof(UserRoleController.UnassignAsync),
            });
            await AddAuthActionAsync<UserTenantController>(_ => new List<string>()
            { nameof(UserTenantController.GetUserTenantOptionsAsync),
              nameof(UserTenantController.SaveUserTenantAsync),
            });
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
            await AssignActionForPermissionAsync<RoleController>(permissionRoleBasicViewList.Id, _ => [nameof(RoleController.GetRolePagingAsync)]);

            // 查看角色详情
            var permissionRoleBasicViewDetail = await AddPermissionAsync(RolePermissionCodes.ViewRoleDetail, "查看角色详情", pgRoleBasic.Id);
            await AssignActionForPermissionAsync<RoleController>(permissionRoleBasicViewDetail.Id, _ => [nameof(RoleController.GetRoleDetailAsync)]);

            // 新增角色
            var permissionRoleBasicOpAdd = await AddPermissionAsync(RolePermissionCodes.AddRole, "新增角色", pgRoleBasic.Id);
            await AssignActionForPermissionAsync<RoleController>(permissionRoleBasicOpAdd.Id, _ => [nameof(RoleController.ExistRoleNameAsync), nameof(RoleController.SaveRoleAsync)]);

            // 编辑角色
            var permissionRoleBasicOpEdit = await AddPermissionAsync(RolePermissionCodes.EditRole, "编辑角色", pgRoleBasic.Id);
            await AssignActionForPermissionAsync<RoleController>(permissionRoleBasicOpEdit.Id, _ => [nameof(RoleController.GetRoleDetailAsync), nameof(RoleController.ExistRoleNameAsync), nameof(RoleController.SaveRoleAsync)]);

            // 删除角色
            var permissionRoleBasicOpDelete = await AddPermissionAsync(RolePermissionCodes.DeleteRole, "删除角色", pgRoleBasic.Id);
            await AssignActionForPermissionAsync<RoleController>(permissionRoleBasicOpEdit.Id, _ => [nameof(RoleController.DeleteRoleAsync)]);

            #endregion

            #region 角色账号管理

            // 角色账号组
            var pgRoleUser = await AddPermissionGroupAsync($"{pgRole.Code}_USER", "角色账号", pgRole.FuncModuleCode, pgRole.Id);

            // 查看角色账号列表
            var permissionRoleUserViewList = await AddPermissionAsync(RolePermissionCodes.ViewRoleUserList, "查看角色账号", pgRoleUser.Id);
            await AssignActionForPermissionAsync<UserController>(permissionRoleUserViewList.Id, _ => [nameof(UserController.GetUserPagingAsync)]);

            // 添加角色账号
            var permissionRoleUserOpAdd = await AddPermissionAsync(RolePermissionCodes.AddRoleUser, "添加角色账号", pgRoleUser.Id);
            await AssignActionForPermissionAsync<UserController>(permissionRoleUserOpAdd.Id, _ => [nameof(UserController.GetUserPagingAsync)]);
            await AssignActionForPermissionAsync<UserRoleController>(permissionRoleUserOpAdd.Id, _ => [nameof(UserRoleController.AssignUserForRoleAsync)]);

            // 移除角色账号
            var permissionRoleUserOpRemove = await AddPermissionAsync(RolePermissionCodes.RemoveRoleUser, "移除角色账号", pgRoleUser.Id);
            await AssignActionForPermissionAsync<UserRoleController>(permissionRoleUserOpRemove.Id, _ => [nameof(UserRoleController.UnassignAsync)]);

            #endregion

            #region 角色权限管理

            // 角色权限组
            var pgRolePermission = await AddPermissionGroupAsync($"{pgRole.Code}_PERMISSION", "角色权限", pgRole.FuncModuleCode, pgRole.Id);

            // 查看角色权限
            var permissionRolePermissionViewList = await AddPermissionAsync(RolePermissionCodes.ViewRolePermissionList, "查看角色权限", pgRolePermission.Id);
            await AssignActionForPermissionAsync<PermissionGroupController>(permissionRolePermissionViewList.Id, _ => [nameof(PermissionGroupController.GetCascadingPermissionGroupsAsync)]);
            await AssignActionForPermissionAsync<RolePermissionController>(permissionRolePermissionViewList.Id, _ => [nameof(RolePermissionController.GetRolePermissionsAsync)]);

            // 修改角色权限
            var permissionRolePermissionOpEdit = await AddPermissionAsync(RolePermissionCodes.EditRolePermission, "修改角色权限", pgRolePermission.Id);
            await AssignActionForPermissionAsync<RolePermissionController>(permissionRolePermissionOpEdit.Id, _ => [nameof(RolePermissionController.AssignPermissionForRoleAsync)]);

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
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicViewList.Id, _ => [nameof(UserController.GetUserPagingAsync)]);

            // 查看账号详情
            var permissionUserBasicViewDetail = await AddPermissionAsync(UserPermissionCodes.ViewUserDetail, "查看账号详情", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicViewDetail.Id, _ => [nameof(UserController.GetUserDetailAsync)]);

            // 新增账号
            var permissionUserBasicOpAdd = await AddPermissionAsync(UserPermissionCodes.AddUser, "新增账号", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicOpAdd.Id, _ => [nameof(UserController.SaveUserAsync), nameof(UserController.ExistAccountNameAsync)]);

            // 编辑账号
            var permissionUserBasicOpEdit = await AddPermissionAsync(UserPermissionCodes.EditUser, "编辑账号", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicOpEdit.Id, _ => [nameof(UserController.SaveUserAsync), nameof(UserController.GetUserDetailAsync), nameof(UserController.ExistAccountNameAsync)]);

            // 修改密码
            var permissionUserBasicOpChangePwd = await AddPermissionAsync(UserPermissionCodes.UpdateUserPassword, "修改密码", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicOpChangePwd.Id, _ => [nameof(UserController.UpdatePasswordAsync)]);

            // 修改自己的密码
            var permissionUserBasicOpChangeSelfPwd = await AddPermissionAsync(UserPermissionCodes.UpdateUserSelfPassword, "修改自己的密码", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicOpChangeSelfPwd.Id, _ => [nameof(UserController.UpdateSelfPasswordAsync)]);

            // 删除账号
            var permissionUserBasicOpDelete = await AddPermissionAsync(UserPermissionCodes.DeleteUser, "删除账号", pgUserBasic.Id);
            await AssignActionForPermissionAsync<UserController>(permissionUserBasicOpDelete.Id, _ => [nameof(UserController.DeleteUserAsync)]);

            #endregion

            #region 账号角色管理

            // 账号基本信息组
            var pgUserRole = await AddPermissionGroupAsync($"{pgUser.Code}_ROLE", "账号角色", pgUser.FuncModuleCode, pgUser.Id);

            // 查看账号角色
            var permissionUserRoleViewList = await AddPermissionAsync(UserPermissionCodes.ViewUserRoleList, "查看账号角色", pgUserRole.Id);
            await AssignActionForPermissionAsync<RoleController>(permissionUserRoleViewList.Id, _ => [nameof(RoleController.GetCascadingRolesAsync)]);
            await AssignActionForPermissionAsync<UserRoleController>(permissionUserRoleViewList.Id, _ => [nameof(UserRoleController.GetUserRolesAsync)]);

            // 修改账号角色
            var permissionUserRoleOpEdit = await AddPermissionAsync(UserPermissionCodes.EditUserRole, "修改账号角色", pgUserRole.Id);
            await AssignActionForPermissionAsync<UserRoleController>(permissionUserRoleViewList.Id, _ => [nameof(UserRoleController.AssignRoleForUserAsync)]);

            #endregion

            #endregion
        }

        #endregion

        #region 初始化菜单

        /// <summary>
        /// 初始化菜单
        /// </summary>
        /// <returns></returns>
        async Task InitMenusAsync()
        {
            ReportMessage("初始化菜单");

            var menuSequence = 1;

            #region 首页

            // 首页Layout
            var indexLayoutMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "index_layout";
                menu.Title = "首页";
                menu.Description = "首页";
                menu.Path = "/";
                menu.Component = "Layout";
                menu.Icon = "home-3-line";
                menu.Status = MenuStatus.Enable;
                menu.Sequence = menuSequence++;
            }).ConfigureAwait(false);

            // 首页页面
            var indexPageMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "index";
                menu.Title = "首页";
                menu.Description = "首页";
                menu.Path = "index";
                menu.Component = "index/index";
                menu.ParentMenuId = indexLayoutMenu.Id;
                menu.Icon = "home-3-line";
                menu.Feature = MenuFeature.NotAuth | MenuFeature.NoClosableTab;
                menu.Edition = AppEdition.Basic;
                menu.Status = MenuStatus.Enable;
                menu.Sequence = menuSequence++;
            }).ConfigureAwait(false);

            #endregion

            #region 角色/账号

            var authLayoutMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "auth_layout";
                menu.Title = "角色/账号";
                menu.Description = "角色/账号";
                menu.Path = "auth";
                menu.Component = "Layout";
                menu.Icon = "group-line";
                menu.Status = MenuStatus.Enable;
                menu.Sequence = menuSequence++;
            }).ConfigureAwait(false);

            #region 角色

            // 角色列表
            var roleListMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "role_list";
                menu.Title = "角色管理";
                menu.Description = "角色管理";
                menu.Path = "role";
                menu.Component = "sys/role/roleList";
                menu.Icon = "group-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, RolePermissionCodes.ViewRoleList).ConfigureAwait(false);

            // 新增角色
            var addRoleMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "add_role";
                menu.Title = "新增角色";
                menu.Description = "新增角色";
                menu.Path = "role/add";
                menu.Component = "sys/role/addRole";
                menu.Icon = "add-box-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.ActiveMenuId = roleListMenu.Id;
                menu.Feature = MenuFeature.Hidden;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, RolePermissionCodes.AddRole).ConfigureAwait(false);

            // 角色详情
            var roleDetailMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "role_detail";
                menu.Title = "角色详情";
                menu.Description = "角色详情";
                menu.Path = "role/detail/:id";
                menu.Component = "sys/role/roleDetail";
                menu.Icon = "file-list-2-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.ActiveMenuId = roleListMenu.Id;
                menu.Feature = MenuFeature.Hidden | MenuFeature.DynamicNewTab;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, RolePermissionCodes.ViewRoleDetail).ConfigureAwait(false);

            #endregion

            #region 账号

            // 账号列表
            var userListMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "user_list";
                menu.Title = "账号管理";
                menu.Description = "账号管理";
                menu.Path = "user";
                menu.Component = "sys/user/userList";
                menu.Icon = "user-3-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, UserPermissionCodes.ViewUserList).ConfigureAwait(false);

            // 新增账号
            var addUserMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "add_user";
                menu.Title = "新增账号";
                menu.Description = "新增账号";
                menu.Path = "user/add";
                menu.Component = "sys/user/addUser";
                menu.Icon = "user-add-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.ActiveMenuId = userListMenu.Id;
                menu.Feature = MenuFeature.Hidden;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, UserPermissionCodes.AddUser).ConfigureAwait(false);

            // 账号详情
            var userDetailMenu = await AddMenuAsync(menu =>
            {
                menu.Name = "user_detail";
                menu.Title = "账号详情";
                menu.Description = "账号详情";
                menu.Path = "user/detail/:id";
                menu.Component = "sys/user/userDetail";
                menu.Icon = "file-list-2-line";
                menu.Status = MenuStatus.Enable;
                menu.ParentMenuId = authLayoutMenu.Id;
                menu.ActiveMenuId = userListMenu.Id;
                menu.Feature = MenuFeature.Hidden | MenuFeature.DynamicNewTab;
                menu.Edition = AppEdition.Basic;
                menu.Sequence = menuSequence++;
            }, UserPermissionCodes.ViewUserDetail).ConfigureAwait(false);

            #endregion

            #endregion
        }

        #endregion

        #region 初始化地区数据

        /// <summary>
        /// 初始化地区数据
        /// </summary>
        /// <returns></returns>
        async Task InitRegionsAsync()
        {
            ReportMessage("初始化地区");
            var regionFilePath = Path.Combine(SixnetApp.RootPath, "Versions", "V1.0.0", "Resources", "l3_region.txt");
            if (File.Exists(regionFilePath))
            {
                using (var reader = new StreamReader(regionFilePath))
                {
                    string line;
                    var datas = new List<Module.Entities.Sys.Region>();
                    while ((line = await reader.ReadLineAsync()) != null)
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                        {
                            var regionData = SixnetJsonSerializer.Deserialize<Module.Entities.Sys.Region>(line, options =>
                            {
                                options.PropertyNamingPolicy = SixnetJsonPropertyNamingPolicy.Default;
                                options.DictionaryKeyNamingPolicy = SixnetJsonPropertyNamingPolicy.Default;
                            });
                            if (regionData?.Id > 0)
                            {
                                datas.Add(regionData);
                                if (datas.Count >= 2000)
                                {
                                    await DataClient.BulkInsertAsync(datas).ConfigureAwait(false);
                                    datas.Clear();
                                }
                            }
                        }
                    }
                    if (!datas.IsNullOrEmpty())
                    {
                        await DataClient.BulkInsertAsync(datas).ConfigureAwait(false);
                        datas.Clear();
                    }
                }
            }
            else
            {
                throw new Exception("未找到地区字典文件");
            }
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
