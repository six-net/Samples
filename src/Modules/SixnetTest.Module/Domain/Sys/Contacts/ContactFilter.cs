using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Contacts
{
    /// <summary>
    /// 联系方式筛选条件
    /// </summary>
    public class ContactFilter : SixnetPagingFilter
    {
        #region Properties

        /// <summary>
        /// 编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 联系人姓名
        /// </summary>
        public string PersonName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 传真
        /// </summary>
        public string Fax { get; set; }

        /// <summary>
        /// 租户编号
        /// </summary>
        public long? TenantId { get; set; }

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

        #endregion

        #region Methods

        /// <summary>
        /// 创建查询对象
        /// </summary>
        /// <param name="useForPaging"></param>
        /// <returns></returns>
        public override ISixnetQueryable CreateQueryable(bool useForPaging = false)
        {
            var contactQueryable = SixnetQuerier.Create<Contact>();

            contactQueryable
            .WhereIf(!Ids.IsNullOrEmpty(), c => Ids.Contains(c.Id))
            .WhereIf(!string.IsNullOrWhiteSpace(PersonName), c => c.PersonName == PersonName)
            .WhereIf(!string.IsNullOrWhiteSpace(Phone), c => c.Phone == Phone)
            .WhereIf(!string.IsNullOrWhiteSpace(Mobile), c => c.Mobile == Mobile)
            .WhereIf(!string.IsNullOrWhiteSpace(Email), c => c.Email == Email)
            .WhereIf(!string.IsNullOrWhiteSpace(Fax), c => c.Fax == Fax)
            .WhereIf(StartCreateDate.HasValue, c => c.CreateDate >= StartCreateDate)
            .WhereIf(EndCreateDate.HasValue, c => c.CreateDate < EndCreateDate.AsFilterEndDateTime(true))
            .WhereIf(CreateUserId.HasValue, c => c.CreateUserId == CreateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(CreateUserName), c => c.CreateUserName == CreateUserName)
            .WhereIf(StartUpdateDate.HasValue, c => c.UpdateDate >= StartUpdateDate)
            .WhereIf(EndUpdateDate.HasValue, c => c.UpdateDate < EndUpdateDate.AsFilterEndDateTime(true))
            .WhereIf(UpdateUserId.HasValue, c => c.UpdateUserId == UpdateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(UpdateUserName), c => c.UpdateUserName == UpdateUserName);

            return contactQueryable;
        }

        #endregion
    }
}