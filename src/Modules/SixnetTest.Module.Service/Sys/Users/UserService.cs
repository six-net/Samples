using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.Business.Sys.Users;
using SixnetTest.Module.DTO.Sys.Users;

namespace SixnetTest.Module.Service.Sys.Users
{
    /// <summary>
    /// 用户应用服务
    /// </summary>
    public class UserService(IUserBusiness userBusiness) : IUserService
    {
        #region 用户登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="loginDto">登录参数</param>
        /// <returns></returns>
        public async Task<LoginResultDto> LoginAsync(LoginDto loginDto)
        {
            return await userBusiness.LoginAsync(loginDto).ConfigureAwait(false);
        }

        #endregion

        #region 获取用户

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        public Task<UserDto> GetUserAsync(UserFilterDto filterDto)
        {
            return userBusiness.GetUserAsync(filterDto);
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        public Task<List<UserDto>> GetUsersAsync(UserFilterDto filterDto)
        {
            return userBusiness.GetUsersAsync(filterDto);
        }

        /// <summary>
        /// 获取用户分页
        /// </summary>
        /// <param name="filterDto"></param>
        /// <returns></returns>
        public Task<SixnetPagingInfo<UserDto>> GetUserPagingAsync(UserFilterDto filterDto)
        {
            return userBusiness.GetUserPagingAsync(filterDto);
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
            return userBusiness.SaveUserAsync(saveUserDto);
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
            return userBusiness.DeleteUserAsync(ids);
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
            return userBusiness.ExistAccountNameAsync(existValueParameter);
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
            return userBusiness.UpdatePasswordAsync(updateUserPasswordDto);
        }

        #endregion
    }
}
