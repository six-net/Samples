using Sixnet.Development.Queryable;
using Sixnet.Model.Paging;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Addresses
{
    /// <summary>
    /// 地址筛选条件
    /// </summary>
    public class AddressFilter : SixnetPagingFilter
    {
        #region Properties

        /// <summary>
        /// 编号
        /// </summary>
        public List<long> Ids { get; set; }

        /// <summary>
        /// 国家地区编号
        /// </summary>
        public long? CountryRegionId { get; set; }

        /// <summary>
        /// 国家地区名称
        /// </summary>
        public string CountryRegionName { get; set; }

        /// <summary>
        /// 省地区编号
        /// </summary>
        public int? ProvinceRegionId { get; set; }

        /// <summary>
        /// 省地区名称
        /// </summary>
        public string ProvinceRegionName { get; set; }

        /// <summary>
        /// 城市地区编号
        /// </summary>
        public long? CityRegionId { get; set; }

        /// <summary>
        /// 城市地区名称
        /// </summary>
        public string CityRegionName { get; set; }

        /// <summary>
        /// 行政区地区编号
        /// </summary>
        public long? DistrictRegionId { get; set; }

        /// <summary>
        /// 行政区地区名称
        /// </summary>
        public string DistrictRegionName { get; set; }

        /// <summary>
        /// 街道地区编号
        /// </summary>
        public long? StreetRegionId { get; set; }

        /// <summary>
        /// 街道地区名称
        /// </summary>
        public string StreetRegionName { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        public string Detail { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string Postcode { get; set; }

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
            var addressQueryable = SixnetQuerier.Create<Address>();

            addressQueryable
            .WhereIf(!Ids.IsNullOrEmpty() && Ids.Count == 1, c => c.Id == Ids.First())
            .WhereIf(!Ids.IsNullOrEmpty(), c => Ids.Contains(c.Id))
            .WhereIf(CountryRegionId.HasValue, c => c.CountryRegionId == CountryRegionId)
            .WhereIf(!string.IsNullOrWhiteSpace(CountryRegionName), c => c.CountryRegionName == CountryRegionName)
            .WhereIf(ProvinceRegionId.HasValue, c => c.ProvinceRegionId == ProvinceRegionId)
            .WhereIf(!string.IsNullOrWhiteSpace(ProvinceRegionName), c => c.ProvinceRegionName == ProvinceRegionName)
            .WhereIf(CityRegionId.HasValue, c => c.CityRegionId == CityRegionId)
            .WhereIf(!string.IsNullOrWhiteSpace(CityRegionName), c => c.CityRegionName == CityRegionName)
            .WhereIf(DistrictRegionId.HasValue, c => c.DistrictRegionId == DistrictRegionId)
            .WhereIf(!string.IsNullOrWhiteSpace(DistrictRegionName), c => c.DistrictRegionName == DistrictRegionName)
            .WhereIf(StreetRegionId.HasValue, c => c.StreetRegionId == StreetRegionId)
            .WhereIf(!string.IsNullOrWhiteSpace(StreetRegionName), c => c.StreetRegionName == StreetRegionName)
            .WhereIf(!string.IsNullOrWhiteSpace(Detail), c => c.Detail == Detail)
            .WhereIf(!string.IsNullOrWhiteSpace(Postcode), c => c.Postcode == Postcode)
            .WhereIf(StartCreateDate.HasValue, c => c.CreateDate >= StartCreateDate)
            .WhereIf(EndCreateDate.HasValue, c => c.CreateDate < EndCreateDate.AsFilterEndDateTime(true))
            .WhereIf(CreateUserId.HasValue, c => c.CreateUserId == CreateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(CreateUserName), c => c.CreateUserName == CreateUserName)
            .WhereIf(StartUpdateDate.HasValue, c => c.UpdateDate >= StartUpdateDate)
            .WhereIf(EndUpdateDate.HasValue, c => c.UpdateDate < EndUpdateDate.AsFilterEndDateTime(true))
            .WhereIf(UpdateUserId.HasValue, c => c.UpdateUserId == UpdateUserId)
            .WhereIf(!string.IsNullOrWhiteSpace(UpdateUserName), c => c.UpdateUserName == UpdateUserName);

            return addressQueryable;
        }

        #endregion
    }
}