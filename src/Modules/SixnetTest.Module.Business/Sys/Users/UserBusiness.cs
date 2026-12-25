using Sixnet.Development.Domain.Service;
using Sixnet.Development.Work;
using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Domain.Sys.Service.Users.Command;
using SixnetTest.Module.Domain.Sys.Service.Users.Query;
using SixnetTest.Module.Domain.Sys.UserRoles;
using SixnetTest.Module.Domain.Sys.Users;
using SixnetTest.Module.DTO.Sys.Users;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Module.Business.Sys.Users
{
    /// <summary>
    /// 用户业务
    /// </summary>
    public class UserBusiness(IUserCommandService userCommandService
            , IUserQueryService userQueryService
            , ISixnetQueryService<UserRole> userRoleQueryService) : IUserBusiness
    {
        #region 获取用户

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        public async Task<UserDto> GetUserAsync(UserFilterDto filterDto)
        {
            var user = await userQueryService.GetAsync(filterDto.MapTo<UserFilter>()).ConfigureAwait(false);
            var userDto = await user.MapToAsync<UserDto>(filterDto).ConfigureAwait(false);
            return userDto;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        public async Task<List<UserDto>> GetUsersAsync(UserFilterDto filterDto)
        {
            var users = await userQueryService.GetListAsync(filterDto.MapTo<UserFilter>()).ConfigureAwait(false);
            var userDtos = await users.MapToAsync<List<UserDto>>(filterDto).ConfigureAwait(false);
            return userDtos;
        }

        /// <summary>
        /// 获取用户分页
        /// </summary>
        /// <param name="filterDto"></param>
        /// <returns></returns>
        public async Task<SixnetPagingInfo<UserDto>> GetUserPagingAsync(UserFilterDto filterDto)
        {
            var userPaging = await userQueryService.GetPagingAsync(filterDto.MapTo<UserFilter>()).ConfigureAwait(false);
            var userDtoPaging = await userPaging.ConvertToAsync<UserDto>(filterDto).ConfigureAwait(false);
            return userDtoPaging;
        }

        #endregion

        #region 用户登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="loginDto">登录参数</param>
        /// <returns></returns>
        public Task<LoginResultDto> LoginAsync(LoginDto loginDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                var loginResult = await userCommandService
                    .LoginAsync(loginDto.MapTo<LoginParameter>())
                    .ConfigureAwait(false);
                await wctx.CommitAsync().ConfigureAwait(false);
                var loginResultDto = loginResult.MapTo<LoginResultDto>();

                // 获取用户角色
                if (loginResultDto.IsSuccess())
                {
                    var userRoles = await userRoleQueryService.GetListAsync(new UserRoleFilter()
                    {
                        UserIds = new List<long>() { loginResultDto.User.Id },
                        RoleStatus = RoleStatus.Enable
                    }).ConfigureAwait(false);
                    loginResultDto.RoleIds = userRoles.Select(c => c.RoleId).Distinct().ToList();
                }
                return loginResultDto;
            });
        }

        #endregion

        #region 保存用户

        /// <summary>
        /// 保存用户
        /// </summary>
        /// <param name="saveUserDto">保存参数</param>
        /// <returns></returns>
        public Task<UserDto> SaveUserAsync(SaveUserDto saveUserDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                var newUser = (await userCommandService.SaveAsync(saveUserDto.MapTo<SaveUserParameter>()).ConfigureAwait(false)).MapTo<UserDto>();
                await wctx.CommitAsync().ConfigureAwait(false);
                return newUser;
            });
        }

        #endregion

        #region 删除用户

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="ids">用户编号</param>
        /// <returns></returns>
        public Task<SixnetResult> DeleteUserAsync(IEnumerable<long> ids)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await userCommandService.DeleteByIdsAsync(ids).ConfigureAwait(false);
                return await wctx.CommitAsync().ConfigureAwait(false)
                    ? SixnetResult.SuccessResult()
                    : SixnetResult.FailedResult();
            });
        }

        #endregion

        #region 检查登录名是否存在

        /// <summary>
        /// 检查登录名是否存在
        /// </summary>
        /// <param name="existValueParameter">检查参数</param>
        /// <returns></returns>
        public Task<bool> ExistAccountNameAsync(SixnetExistValueParameter<string, long> existValueParameter)
        {
            return userQueryService.ExistAccountNameAsync(existValueParameter);
        }

        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="updateUserPasswordDto">修改密码参数</param>
        /// <returns></returns>
        public Task UpdatePasswordAsync(UpdateUserPasswordDto updateUserPasswordDto)
        {
            return SixnetUnitOfWork.ExecuteAsync(async wctx =>
            {
                await userCommandService.UpdatePasswordAsync(updateUserPasswordDto.MapTo<UpdateUserPasswordParameter>()).ConfigureAwait(false);
                await wctx.CommitAsync().ConfigureAwait(false);
            });
        }

        #endregion
    }
}
