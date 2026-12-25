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
    /// 为用户分配角色参数
    /// </summary>
    public class AssignRoleForUserParameter: ISixnetMappable
    {
        /// <summary>
        /// 用户编号
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 角色编号
        /// </summary>
        public List<long> RoleIds { get; set; }

        /// <summary>
        /// 变更方式
        /// </summary>
        public RelationDataChangeMethod ChangeMethod { get; set; } = RelationDataChangeMethod.FullCover;
    }
}
