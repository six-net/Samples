using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Sixnet.Exceptions;
using Sixnet.Model;
using Sixnet.Model.Paging;
using Sixnet.Security.Cryptography;
using Sixnet.Security.Permission;
using Sixnet.Serialization.Json;
using Sixnet.Session;
using Sixnet.Token.Jwt;
using Sixnet.Web.Security.Authorization;
using Sixnet.Web.Utility;
using SixnetTest.Constants;
using SixnetTest.Enumerations;
using SixnetTest.Models;
using SixnetTest.Module.DTO.Sys.Permissions;
using SixnetTest.Module.DTO.Sys.Users;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Service.Sys.Permissions;
using SixnetTest.Module.Service.Sys.Users;

namespace SixnetTest.Api.Areas.Console.Controllers.Sys
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserController(IUserService userService
            , IOptionsMonitor<SixnetRsaOptions> rsaOptions
            , IPermissionService permissionService) : ConsoleApiBaseController
    {
        #region 用户登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("login")]
        [AllowAnonymous]
        public async Task<SixnetResult<SixnetJwtToken>> LoginAsync([FromBody] string request)
        {
            //解密数据
            var jsonData = SixnetRSAHelper.Decrypt(request, rsaOptions.CurrentValue.PrivateKey);
            var loginData = SixnetJsonSerializer.Deserialize<LoginDto>(jsonData);
            loginData.AppTerminal = AppTerminal.Console;
            var loginResult = await userService.LoginAsync(loginData).ConfigureAwait(false);
            if (loginResult?.ResponseType == LoginResponseType.Success)
            {
                var user = loginResult.User;
                var authUser = new SixnetUserInfo()
                {
                    Id = user.Id.ToString(),
                    Name = user.AccountName,
                    PersonName = user.PersonName,
                    DisplayName = user.PersonName,
                    IsAdmin = user.Super,
                    Roles = new HashSet<string>(loginResult.RoleIds?.Select(c => c.ToString()).ToList() ?? new List<string>(0))
                };
                var jwtToken = await SixnetJwtToken.CreateAsync(authUser);
                return SixnetResult<SixnetJwtToken>.SuccessResult(jwtToken);
            }
            else
            {
                return SixnetResult<SixnetJwtToken>.FailedResult(loginResult?.Message);
            }
        }

        #endregion

        #region 刷新Token

        /// <summary>
        /// 刷新Token
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("refresh-token")]
        [IgnoreAuthorize]
        public async Task<SixnetJwtToken> RefreshAsync(SixnetJwtToken request)
        {
            return await request.RefreshAsync();
        }

        #endregion

        #region 获取登录用户信息

        /// <summary>
        /// 获取登录用户信息
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("get-current-user-info")]
        [IgnoreAuthorize]
        public async Task<LoginUserInfoDto> GetLoginUserInfoAsync()
        {
            #region 获取用户基本信息

            var userId = SixnetSessionContext.GetUserId<long>();
            var user = await userService.GetUserAsync(new UserFilterDto()
            {
                Ids = [userId],
                IncludeSuperUser = true
            }).ConfigureAwait(false);

            SixnetThrower.ThrowAppExceptionIf(user == null, "获取用户信息失败");

            var nowDate = DateTimeOffset.Now;
            var loginUserInfo = new LoginUserInfoDto()
            {
                Sign = $"{user.AccountName}_{nowDate:yyyy~MM~dd~HH~mm~ss}_{(user.Super ? "sntsam" : "sntrur")}".MD5(),
                UserName = user.AccountName,
                DisplayName = user.PersonName,
                Avatar = HttpClientHelper.GetFullPath(user.Avatar, FileObjectNames.UserAvatar),
                LoginTime = nowDate
            };

            #endregion

            #region 获取用户权限

            List<string> permissionIds = null;
            if (!user.Super)
            {
                var userPermissions = await permissionService.GetPermissionsAsync(new PermissionFilterDto()
                {
                    UserIds = [userId],
                    Status = PermissionStatus.Enable
                }).ConfigureAwait(false);
                permissionIds = userPermissions?.Select(x => x.Id.ToString()).ToList() ?? new List<string>(0);
                loginUserInfo.Permissions = permissionIds;
                await SixnetPermissionManager.SetObjectPermissionAsync(PermissionObjectType.User, userId.ToString(), permissionIds);
            }

            #endregion

            return loginUserInfo;
        }

        #endregion

        #region 注销

        /// <summary>
        /// 注销
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("logout")]
        [IgnoreAuthorize]
        public async Task<SixnetResult> LogoutAsync()
        {
            await SixnetJwtToken.DestroyCurrentUserAsync();
            await SixnetPermissionManager.DeleteObjectPermissionAsync(PermissionObjectType.User, User?.Id);
            return SixnetResult.SuccessResult();
        }

        #endregion

        #region 查询用户

        /// <summary>
        /// 查询用户
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("query-user")]
        [HttpPost]
        public Task<SixnetPagingInfo<UserDto>> GetUserPagingAsync(UserFilterDto request)
        {
            return userService.GetUserPagingAsync(request);
        }

        #endregion

        #region 获取用户详情

        /// <summary>
        /// 获取用户详情
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("get-user-detail")]
        [HttpPost]
        public async Task<DataDetailResult<UserDto>> GetUserDetailAsync(SixnetLongId request)
        {
            // 获取数据
            UserDto data = null;
            if (request?.Id > 0)
            {
                var filter = new UserFilterDto()
                {
                    Ids = [request.Id],
                    IncludeSuperUser = User.IsAdmin
                };
                filter.Need(nameof(UserDto.Address));
                data = await userService.GetUserAsync(filter);
            }
            // 配置
            var options = new
            {
                // 用户状态
                Status = UserStatus.Running.GetEnumNameValues(),
                // 用户类型
                Types = UserType.Management.GetEnumNameValues(),
                // 终端
                Terminals = AppTerminal.Console.GetEnumNameValues(),
                // 性别
                Genders = Gender.Man.GetEnumNameValues(),
                // 验证规则
                FormRules = UserDto.GetAsyncValidatorRules()
            };

            return new DataDetailResult<UserDto>()
            {
                Data = data,
                Options = options
            };
        }

        #endregion

        #region 保存用户

        /// <summary>
        /// 保存用户
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("save-user")]
        [HttpPost]
        public async Task<UserDto> SaveUserAsync(SaveUserDto request)
        {
            var newUser = await userService.SaveUserAsync(request).ConfigureAwait(false);
            return (await GetUserDetailAsync(new SixnetLongId() { Id = newUser.Id }).ConfigureAwait(false))?.Data;
        }

        #endregion

        #region 删除用户

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("delete-user")]
        [HttpPost]
        public Task<SixnetResult> DeleteUserAsync(SixnetLongIds request)
        {
            return userService.DeleteUserAsync(request.Ids);
        }

        #endregion

        #region 检查登录名是否存在

        /// <summary>
        /// 检查登录名是否存在
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [Route("exist-user-account-name")]
        [HttpPost]
        public Task<bool> ExistAccountNameAsync(SixnetExistValueParameter<string, long> request)
        {
            return userService.ExistAccountNameAsync(request);
        }

        #endregion

        #region 修改密码

        /// <summary>
        /// 修改用户密码
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("update-password")]
        public Task UpdatePasswordAsync(UpdateUserPasswordByAdminDto request)
        {
            return userService.UpdatePasswordAsync(new UpdateUserPasswordDto()
            {
                UserId = request.UserId,
                NewPassword = request.NewPassword
            });
        }

        /// <summary>
        /// 修改登录用户密码
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("update-self-password")]
        public Task UpdateSelfPasswordAsync(UpdateUserPasswordBySelfDto request)
        {
            return userService.UpdatePasswordAsync(new UpdateUserPasswordDto()
            {
                UserId = SixnetSessionContext.GetUserId<int>(),
                CheckCurrent = true,
                NewPassword = request.NewPassword,
                CurrentPassword = request.CurrentPassword
            });
        }

        #endregion
    }
}
