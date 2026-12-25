using Sixnet.Development.Data;
using Sixnet.Development.Data.Field;
using Sixnet.Development.Domain.Model;
using Sixnet.Development.Domain.Service;
using Sixnet.Development.Events;
using Sixnet.Exceptions;
using Sixnet.Localization;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.Service.Addresses.Command;
using SixnetTest.Module.Domain.Sys.Service.Users.Query;
using SixnetTest.Module.Domain.Sys.Users;
using SixnetTest.Module.Entities.Sys;
using SixnetTest.Module.Enumerations.Sys;
using SixnetTest.Module.Events.Sys.Users;
using SixnetTest.Module.Resources.Sys.Keys;

namespace SixnetTest.Module.Domain.Sys.Service.Users.Command
{
    /// <summary>
    /// 用户业务服务
    /// </summary>
    public class UserCommandService(IAddressCommandService addressCommandService
        , IUserQueryService userQueryService) : SixnetBaseCommandService<User>, IUserCommandService
    {
        #region 保存用户

        /// <summary>
        /// 保存数据前
        /// </summary>
        /// <param name="context"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataBeforeAsync(SixnetSaveDataContext<User> context, Action<SixnetDataOperationOptions> configure = null)
        {
            if (context?.SaveInfo is not SaveUserParameter saveInfo)
            {
                return;
            }
            var newData = context.NewData;

            // 编辑
            if (context.IsUpdate)
            {
                var oldData = context.OldData;

                // 解锁用户，重置失败次数
                if (oldData.Status == UserStatus.Locked && newData.Status == UserStatus.Running)
                {
                    newData.AuthFailNum = 0;
                }

                // 不更新登录密码,用户标识
                context.ConfigureUpdate(updateOptions =>
                {
                    updateOptions.IgnoreFields(nameof(User.Password), nameof(User.Super));
                });
            }
            else
            {
                // 检查登录名是否存在
                var hasAccountName = await userQueryService.ExistAccountNameAsync(new SixnetExistValueParameter<string, long>()
                {
                    Value = newData.AccountName,
                    CurrentId = 0
                }).ConfigureAwait(false);
                SixnetThrower.ThrowAppExceptionIf(hasAccountName, UserResourceKeys.user_property_account_name_already_exists);

                // 密码加密
                newData.Password = User.EncryptPassword(newData.Password, newData.AccountName);
                newData.Super = false;
            }

            // 保存地址
            var newAddress = saveInfo.Address;
            if (newAddress != null)
            {
                newAddress.Id = 0;
                newAddress = await addressCommandService.SaveAsync(newAddress).ConfigureAwait(false);
            }
            newData.AddressId = newAddress?.Id;
        }

        /// <summary>
        /// 保存数据后
        /// </summary>
        /// <param name="saveContext"></param>
        /// <param name="configure"></param>
        /// <returns></returns>
        protected override async Task SaveDataAfterAsync(SixnetSaveDataContext<User> saveContext, Action<SixnetDataOperationOptions> configure = null)
        {
            var newUser = saveContext.SaveInfo.Data;
            var oldUser = saveContext.OldData;

            if (saveContext.IsUpdate)
            {
                // 发布用户更新事件
                await SixnetEventBus.PublishAsync(new UserUpdatedEvent()
                {
                    NewUser = newUser,
                    OldUser = oldUser
                });
            }
        }

        #endregion

        #region 登录

        /// <summary>
        /// 用户登录
        /// </summary>
        /// <param name="parameter">登录参数</param>
        /// <returns></returns>
        public async Task<LoginResult> LoginAsync(LoginParameter parameter)
        {
            // 参数验证
            parameter.Validate(nameof(parameter));
            // 获取用户
            var user = await repository.GetAsync(u => u.AccountName == parameter.UserName).ConfigureAwait(false);
            if (user == null)
            {
                return LoginResult.UserNameOrPasswordIncorrect();
            }
            var maxAuthFailNum = 5;
            // 验证密码
            var passwordCorrect = string.Equals(user.Password, User.EncryptPassword(parameter.Password, user.AccountName), StringComparison.OrdinalIgnoreCase);
            LoginResult loginResult = null;
            if (passwordCorrect)
            {
                if (!user.Super)
                {
                    // 用户是否已锁定
                    if (user.Status == UserStatus.Locked)
                    {
                        return LoginResult.UserLocked();
                    }
                    // 登录端验证
                    if (!user.AllowTerminal(parameter.AppTerminal))
                    {
                        return LoginResult.NoneAuthTerminal();
                    }
                    // 清除失败次数
                    if (user.AuthFailNum > 0)
                    {
                        user.AuthFailNum = 0;
                        await UpdateAsync(u => u.AuthFailNum == 0, u => u.Id == user.Id).ConfigureAwait(false);
                    }
                }
                loginResult = LoginResult.Success(user);
            }
            else
            {
                if (!user.Super)
                {
                    // 记录失败次数
                    user.AuthFailNum += 1;
                    var updateFields = SixnetFieldsAssignment.Create<User>(u => u.AuthFailNum == user.AuthFailNum);
                    if (maxAuthFailNum > 0 && user.AuthFailNum >= maxAuthFailNum)
                    {
                        updateFields.SetNewValue<User>(u => u.Status == UserStatus.Locked);
                    }
                    await UpdateAsync(updateFields, u => u.Id == user.Id).ConfigureAwait(false);
                }
                loginResult = LoginResult.UserNameOrPasswordIncorrect();
            }
            loginResult.MaxAllowFailNum = maxAuthFailNum;
            loginResult.HasFailedNum = user.AuthFailNum;
            return loginResult;
        }

        #endregion

        #region 修改密码

        /// <summary>
        /// 修改密码
        /// </summary>
        /// <param name="parameter">修改密码参数</param>
        /// <returns></returns>
        public async Task UpdatePasswordAsync(UpdateUserPasswordParameter parameter)
        {
            // 参数验证
            parameter.Validate(nameof(parameter));

            var user = await repository.GetAsync(u => u.Id == parameter.UserId).ConfigureAwait(false);
            SixnetThrower.ThrowUnspecifiedIf<User>(user == null);
            var newPassword = User.EncryptPassword(parameter.NewPassword, user.AccountName);
            // 验证当前密码
            SixnetThrower.ThrowAppExceptionIf(parameter.CheckCurrent && !string.Equals(user.Password, User.EncryptPassword(parameter.CurrentPassword, user.AccountName), StringComparison.OrdinalIgnoreCase), UserResourceKeys.user_current_password_error);
            // 验证新密码
            SixnetThrower.ThrowAppExceptionIf(parameter.CheckCurrent && string.Equals(user.Password, newPassword, StringComparison.OrdinalIgnoreCase), UserResourceKeys.user_new_password_same_as_current);
            var updateNum = await UpdateAsync(u => u.Password == newPassword, u => u.Id == user.Id).ConfigureAwait(false);
            SixnetThrower.ThrowAppExceptionIf(updateNum != 1, SixnetResourceKeys.update_failed);
        }

        #endregion
    }
}
