using Sixnet.Development.Entity;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 地址
    /// </summary>
    [SixnetEntity(TableName = "Sys_Address", Module = "Sys", Description = "地址")]
    public class Address : SixnetArchiveableAutoIdCreateUpdateDateEntity<long, Address>
    {
        #region Properties

        /// <summary>
        /// 国家地区编号
        /// </summary>
        [SixnetEntityField(Description = "国家地区编号")]
        public int? CountryRegionId { get; set; }

        /// <summary>
        /// 国家地区名称
        /// </summary>
        [SixnetEntityField(Description = "国家地区名称", DbLength = 100)]
        public string CountryRegionName { get; set; }

        /// <summary>
        /// 省地区编号
        /// </summary>
        [SixnetEntityField(Description = "省地区编号")]
        public long? ProvinceRegionId { get; set; }

        /// <summary>
        /// 省地区名称
        /// </summary>
        [SixnetEntityField(Description = "省地区名称", DbLength = 100)]
        public string ProvinceRegionName { get; set; }

        /// <summary>
        /// 城市地区编号
        /// </summary>
        [SixnetEntityField(Description = "城市地区编号")]
        public long? CityRegionId { get; set; }

        /// <summary>
        /// 城市地区名称
        /// </summary>
        [SixnetEntityField(Description = "城市地区名称", DbLength = 100)]
        public string CityRegionName { get; set; }

        /// <summary>
        /// 行政区地区编号
        /// </summary>
        [SixnetEntityField(Description = "行政区地区编号")]
        public long? DistrictRegionId { get; set; }

        /// <summary>
        /// 行政区地区名称
        /// </summary>
        [SixnetEntityField(Description = "行政区地区名称", DbLength = 100)]
        public string DistrictRegionName { get; set; }

        /// <summary>
        /// 街道地区编号
        /// </summary>
        [SixnetEntityField(Description = "街道地区编号")]
        public long? StreetRegionId { get; set; }

        /// <summary>
        /// 街道地区名称
        /// </summary>
        [SixnetEntityField(Description = "街道地区名称", DbLength = 200)]
        public string StreetRegionName { get; set; }

        /// <summary>
        /// 详情
        /// </summary>
        [SixnetEntityField(Description = "详情", DbLength = 500)]
        public string Detail { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        [SixnetEntityField(Description = "邮编", DbLength = 15)]
        public string Postcode { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        [SixnetEntityField(Description = "经度", DbLength = 50)]
        public string Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        [SixnetEntityField(Description = "纬度", DbLength = 50)]
        public string Latitude { get; set; }

        #endregion
    }
}