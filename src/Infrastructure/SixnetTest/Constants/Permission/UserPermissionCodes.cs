using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SixnetTest.Constants.Permission
{
    /// <summary>
    /// 账户相关权限编码
    /// </summary>
    public static class UserPermissionCodes
    {
        #region 基础功能

        /// <summary>
        /// 查看账号列表
        /// </summary>
        public const string ViewUserList = nameof(ViewUserList);

        /// <summary>
        /// 查看账号详情
        /// </summary>
        public const string ViewUserDetail = nameof(ViewUserDetail);

        /// <summary>
        /// 新增账号
        /// </summary>
        public const string AddUser = nameof(AddUser);

        /// <summary>
        /// 编辑账号
        /// </summary>
        public const string EditUser = nameof(EditUser);

        /// <summary>
        /// 删除账号
        /// </summary>
        public const string DeleteUser = nameof(DeleteUser);

        /// <summary>
        /// 修改密码
        /// </summary>
        public const string UpdateUserPassword = nameof(UpdateUserPassword);

        /// <summary>
        /// 修改自己的密码
        /// </summary>
        public const string UpdateUserSelfPassword = nameof(UpdateUserSelfPassword);

        #endregion

        #region 账号角色

        /// <summary>
        /// 查看账号角色列表
        /// </summary>
        public const string ViewUserRoleList = nameof(ViewUserRoleList);

        /// <summary>
        /// 修改账号角色
        /// </summary>
        public const string EditUserRole = nameof(EditUserRole);

        #endregion
    }
}
