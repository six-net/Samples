using Sixnet.Development.Entity;
using Sixnet.Model;
using Sixnet.Validation;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 权限分组
    /// </summary>
    [SixnetEntity(TableName = "Sys_PermissionGroup", Module = "Sys", Description = "权限分组")]
    public class PermissionGroup : SixnetArchiveableAutoIdCreateUpdateDateEntity<long, PermissionGroup>
    {
        #region Properties

        /// <summary>
        /// 功能模块编码
        /// </summary>
        [SixnetEntityField(Description = "功能模块编码", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 100)]
        public string FuncModuleCode { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        [SixnetEntityField(Description = "编码", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 100)]
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [SixnetEntityField(Description = "名称", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 200)]
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [SixnetEntityField(Description = "描述", DbLength = 200)]
        public string Description { get; set; }

        /// <summary>
        /// 父级分组编号
        /// </summary>
        [SixnetEntityField(Description = "父级分组编号", DbFeature = SixnetFieldDbFeature.NotNull)]
        public long ParentId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [SixnetEntityField(Description = "排序", DbFeature = SixnetFieldDbFeature.NotNull)]
        public double Sequence { get; set; }

        #endregion
    }
}