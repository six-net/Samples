using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.PermissionGroups
{
    /// <summary>
    /// 权限分组筛选条件
    /// </summary>
    public class PermissionGroupFilter : SixnetQueryableFilter
    {
        #region Properties

        /// <summary>
        /// 编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 排除的编号
        /// </summary>
        public List<long> ExcludeIds { get; set; }

        /// <summary>
        /// 编码
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 父级分组编号
        /// </summary>
        public long? ParentId { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public float? Sequence { get; set; }

        /// <summary>
        /// 开始创建时间
        /// </summary>
        public DateTimeOffset? StartCreateDate { get; set; }
        /// <summary>

        /// 结束创建时间
        /// </summary>
        public DateTimeOffset? EndCreateDate { get; set; }

        /// <summary>
        /// 创建人编号
        /// </summary>
        public long? CreateUserId { get; set; }

        /// <summary>
        /// 创建人名称
        /// </summary>
        public string CreateUserName { get; set; }

        /// <summary>
        /// 开始更新时间
        /// </summary>
        public DateTimeOffset? StartUpdateDate { get; set; }
        /// <summary>

        /// 结束更新时间
        /// </summary>
        public DateTimeOffset? EndUpdateDate { get; set; }

        /// <summary>
        /// 更新人编号
        /// </summary>
        public long? UpdateUserId { get; set; }

        /// <summary>
        /// 更新人名称
        /// </summary>
        public string UpdateUserName { get; set; }

        /// <summary>
        /// 已归档
        /// </summary>
        public bool? IsArchived { get; set; }

        /// <summary>
        /// 是否加载权限数据
        /// </summary>
        public bool? LoadPermission { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var permissionGroupQueryable = SixnetQuerier.Create<PermissionGroup>();

            permissionGroupQueryable
            .WhereIf(!Ids.IsNullOrEmpty(), c => Ids.Contains(c.Id))
            .WhereIf(!ExcludeIds.IsNullOrEmpty(), c => !ExcludeIds.Contains(c.Id))
            .WhereIf(!string.IsNullOrWhiteSpace(Code), c => c.Code == Code)
            .WhereIf(!string.IsNullOrWhiteSpace(Name), c => c.Name == Name)
            .WhereIf(ParentId.HasValue, c => c.ParentId == ParentId)
            .WhereIf(Sequence.HasValue, c => c.Sequence == Sequence)
            .WhereIf(StartCreateDate.HasValue, c => c.CreateDate >= StartCreateDate)
            .WhereIf(EndCreateDate.HasValue, c => c.CreateDate < EndCreateDate.AsFilterEndDateTime(true))
            .WhereIf(CreateUserId.HasValue, c => c.CreateUserId == CreateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(CreateUserName), c => c.CreateUserName == CreateUserName)
            .WhereIf(StartUpdateDate.HasValue, c => c.UpdateDate >= StartUpdateDate)
            .WhereIf(EndUpdateDate.HasValue, c => c.UpdateDate < EndUpdateDate.AsFilterEndDateTime(true))
            .WhereIf(UpdateUserId.HasValue, c => c.UpdateUserId == UpdateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(UpdateUserName), c => c.UpdateUserName == UpdateUserName)
            .WhereIf(IsArchived.HasValue, c => c.IsArchived == IsArchived);

            return permissionGroupQueryable;
        }

        #endregion
    }
}