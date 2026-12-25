using Sixnet.Development.Entity;
using Sixnet.Model;
using Sixnet.Validation;
using SixnetTest.Module.Enumerations.Sys;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 权限
    /// </summary>
    [SixnetEntity(TableName = "Sys_Permission", Module = "Sys", Description = "权限", PrimaryKeyStartValue = 100000)]
    public class Permission : SixnetArchiveableAutoIdCreateUpdateDateEntity<long, Permission>
    {
        #region Properties

        /// <summary>
        /// 权限码
        /// </summary>
        [SixnetEntityField(Description = "权限码", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 200)]
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        [SixnetEntityField(Description = "名称", DbFeature = SixnetFieldDbFeature.NotNull, DbLength = 200)]
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        [SixnetEntityField(Description = "状态", DbFeature = SixnetFieldDbFeature.NotNull)]
        public PermissionStatus Status { get; set; }

        /// <summary>
        /// 说明
        /// </summary>
        [SixnetEntityField(Description = "说明", DbLength = 500)]
        public string Description { get; set; }

        /// <summary>
        /// 权限组编号
        /// </summary>
        [SixnetEntityField(Description = "权限组编号", DbFeature = SixnetFieldDbFeature.NotNull)]
        public long PermissionGroupId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        [SixnetEntityField(Description = "排序", DbFeature = SixnetFieldDbFeature.NotNull)]
        public double Sequence { get; set; }

        #endregion
    }
}