using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SixnetTest.Constants.Permission
{
    /// <summary>
    /// 角色相关权限编码
    /// </summary>
    public static class RolePermissionCodes
    {
        #region 基础功能

        /// <summary>
        /// 查看角色列表
        /// </summary>
        public const string ViewRoleList = nameof(ViewRoleList);

        /// <summary>
        /// 查看角色详情
        /// </summary>
        public const string ViewRoleDetail = nameof(ViewRoleDetail);

        /// <summary>
        /// 新增角色
        /// </summary>
        public const string AddRole = nameof(AddRole);

        /// <summary>
        /// 编辑角色
        /// </summary>
        public const string EditRole = nameof(EditRole);

        /// <summary>
        /// 删除角色
        /// </summary>
        public const string DeleteRole = nameof(DeleteRole);

        #endregion

        #region 角色账号

        /// <summary>
        /// 查看角色账号列表
        /// </summary>
        public const string ViewRoleUserList = nameof(ViewRoleUserList);

        /// <summary>
        /// 添加角色账号
        /// </summary>
        public const string AddRoleUser = nameof(AddRoleUser);

        /// <summary>
        /// 移除角色账号
        /// </summary>
        public const string RemoveRoleUser = nameof(RemoveRoleUser);

        #endregion

        #region 角色权限

        /// <summary>
        /// 查看角色权限
        /// </summary>
        public const string ViewRolePermissionList = nameof(ViewRolePermissionList);

        /// <summary>
        /// 修改角色权限
        /// </summary>
        public const string EditRolePermission = nameof(EditRolePermission);

        #endregion

    }
}
