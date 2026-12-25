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
    /// 分配权限给角色参数
    /// </summary>
    public class AssignPermissionForRoleParameter : ISixnetMappable
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public long RoleId { get; set; }

        /// <summary>
        /// 权限编号
        /// </summary>
        public List<long> PermissionIds { get; set; }

        /// <summary>
        /// 变更方式
        /// </summary>
        public RelationDataChangeMethod ChangeMethod { get; set; } = RelationDataChangeMethod.FullCover;
    }
}
