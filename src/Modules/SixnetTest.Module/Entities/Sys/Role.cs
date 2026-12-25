using Sixnet.Development.Entity;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 角色
    /// </summary>
    [SixnetEntity(TableName = "Sys_Role", Module = "Sys", Description = "角色", Style = SixnetEntityStyle.Versioning)]
    public class Role : SixnetVersioningArchiveableAutoIdCreateUpdateDateEntity<long, Role>
    {
        #region Properties

        /// <summary>
        /// 名称
        /// </summary>
        [SixnetEntityField(Description = "名称", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 100)]
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [SixnetEntityField(Description = "描述", DbLength = 100)]
        public string Description { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SixnetEntityField(Description = "状态", DbFeature = SixnetFieldDbFeature.NotNull)]
        public RoleStatus Status { get; set; }

        #endregion
    }
}