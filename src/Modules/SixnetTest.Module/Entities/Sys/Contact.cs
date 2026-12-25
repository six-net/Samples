using Sixnet.Development.Entity;
using Sixnet.Model;
using Sixnet.Validation;

namespace SixnetTest.Module.Entities.Sys
{
    /// <summary>
    /// 联系方式
    /// </summary>
    [SixnetEntity(TableName = "Sys_Contact", Module = "Sys", Description = "联系方式")]
    public class Contact : SixnetArchiveableAutoIdCreateUpdateDateEntity<long, Contact>
    {
        #region Properties

        /// <summary>
        /// 联系人姓名
        /// </summary>
        [SixnetEntityField(Description = "联系人姓名", DbLength = 200)]
        public string PersonName { get; set; }

        /// <summary>
        /// 联系电话
        /// </summary>
        [SixnetEntityField(Description = "联系电话", DbLength = 50)]
        public string Phone { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        [SixnetEntityField(Description = "手机", DbLength = 50)]
        public string Mobile { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        [SixnetEntityField(Description = "邮箱", DbLength = 100)]
        public string Email { get; set; }

        /// <summary>
        /// 传真
        /// </summary>
        [SixnetEntityField(Description = "传真", DbLength = 50)]
        public string Fax { get; set; }

        #endregion
    }
}