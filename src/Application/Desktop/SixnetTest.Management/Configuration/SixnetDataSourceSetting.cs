// "Company © 2025. All rights reserved."

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Sixnet.Development.Data;
using Sixnet.Development.Entity;

namespace SixnetTest.Management.Configuration
{
    [SixnetEntity(TableName = "SIXNET_DATA_SOURCE_SETTING",IsSystem = true)]
    public class SixnetDataSourceSetting : SixnetBaseEntity<SixnetDataSourceSetting>
    {
        [SixnetEntityField(DbRole = SixnetFieldRole.PrimaryKey | SixnetFieldRole.Increment)]
        public long Id { get; set; }

        /// <summary>
        /// Name
        /// </summary>
        [SixnetEntityField]
        public string Name { get; set; }

        [SixnetEntityField]
        public SixnetDatabaseType DatabaseType { get; set; }

        [SixnetEntityField]
        public string Host { get; set; }

        [SixnetEntityField]
        public string Port { get; set; }

        [SixnetEntityField]
        public string DatabaseName { get; set; }

        [SixnetEntityField]
        public string UserName { get; set; }

        [SixnetEntityField]
        public string Password { get; set; }

        /// <summary>
        /// Connection string
        /// </summary>
        [SixnetEntityField]
        public string ConnectionString { get; set; }
    }
}
