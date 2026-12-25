using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sixnet.Model;
using SixnetTest.Enumerations;

namespace SixnetTest.Module.Domain.Sys.RolePermissions
{
    /// <summary>
    /// 分配角色给权限参数
    /// </summary>
    public class AssignRoleForPermissionParameter : ISixnetMappable
    {
        /// <summary>
        /// 权限编号
        /// </summary>
        public long PermissionId { get; set; }

        /// <summary>
        /// 角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 变更方式
        /// </summary>
        public RelationDataChangeMethod ChangeMethod { get; set; } = RelationDataChangeMethod.Increment;
    }
}
