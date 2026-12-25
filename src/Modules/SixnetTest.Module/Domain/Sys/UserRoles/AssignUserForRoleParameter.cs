using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sixnet.Model;
using SixnetTest.Enumerations;

namespace SixnetTest.Module.Domain.Sys.UserRoles
{
    /// <summary>
    /// 为角色分配用户参数
    /// </summary>
    public class AssignUserForRoleParameter : ISixnetMappable
    {
        /// <summary>
        /// 角色编号
        /// </summary>
        public long RoleId { get; set; }

        /// <summary>
        /// 用户编号
        /// </summary>
        public List<long> UserIds { get; set; }

        /// <summary>
        /// 变更方式
        /// </summary>
        public RelationDataChangeMethod ChangeMethod { get; set; } = RelationDataChangeMethod.Increment;
    }
}
