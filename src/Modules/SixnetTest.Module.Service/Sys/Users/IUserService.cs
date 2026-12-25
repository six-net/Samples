using Sixnet.Model;
using Sixnet.Model.Paging;
using SixnetTest.Module.DTO.Sys.Users;

namespace SixnetTest.Module.Service.Sys.Users
{
    /// <summary>
    /// 用户应用服务
    /// </summary>
    public interface IUserService
    {
        #region 用户登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="loginDto">登录参数</param>
        /// <returns></returns>
        Task<LoginResultDto> LoginAsync(LoginDto loginDto);

        #endregion

        #region 获取用户

        /// <summary>
        /// 获取用户
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        Task<UserDto> GetUserAsync(UserFilterDto filterDto);

        /// <summary>
        /// 获取用户列表
        /// </summary>
        /// <param name="filterDto">筛选参数</param>
        /// <returns></returns>
        Task<List<UserDto>> GetUsersAsync(UserFilterDto filterDto);

        /// <summary>
        /// 获取用户分页
        /// </summary>
        /// <param name="filterDto"></param>
        /// <returns></returns>
        Task<SixnetPagingInfo<UserDto>> GetUserPagingAsync(UserFilterDto filterDto);

        #endregion

        #region 保存用户

        /// <summary>
        /// 保存用户
        /// </summary>
        /// <param name="saveUserDto">保存参数</param>
        /// <returns></returns>
        Task<UserDto> SaveUserAsync(SaveUserDto saveUserDto);

        #endregion

        #region 删除用户

        /// <summary>
        /// 删除用户
        /// </summary>
        /// <param name="ids">用户编号</param>
        /// <returns></returns>
        Task<SixnetResult> DeleteUserAsync(IEnumerable<long> ids);

        #endregion

        #region 检查登录名是否存在

        /// <summary>
        /// 检查登录名是否存在
        /// </summary>
        /// <param name="existValueParameter">检查参数</param>
        /// <returns></returns>
        Task<bool> ExistAccountNameAsync(SixnetExistValueParameter<string, long> existValueParameter);

        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="updateUserPasswordDto">修改密码参数</param>
        /// <returns></returns>
        Task UpdatePasswordAsync(UpdateUserPasswordDto updateUserPasswordDto);

        #endregion
    }
}
