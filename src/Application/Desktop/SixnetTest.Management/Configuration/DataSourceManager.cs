// "Company © 2025. All rights reserved."

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Sixnet;
using Sixnet.App;
using Sixnet.Development.Data;
using Sixnet.Development.Data.Database;

namespace SixnetTest.Management.Configuration
{
    /// <summary>
    /// Data source manager
    /// </summary>
    internal static class DataSourceManager
    {
        static readonly SixnetDatabaseServer SERVER;

        static DataSourceManager()
        {
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), SixnetApp.Current.Name, "sixnet.db");
            SERVER = new SixnetDatabaseServer()
            {
                DatabaseType = SixnetDatabaseType.SQLite,
                ConnectionString = $"Data Source={path};",
                Name = "SIXNET_MANAGEMENT",
                Role = SixnetDatabaseServerRole.Default
            };
            using (var client = SixnetDataManager.GetClient(SERVER, true))
            {
                client.CreateTable<SixnetDataSourceSetting>();
                client.Commit();
            }
        }

        #region 获取所有数据源

        /// <summary>
        /// 获取所有数据源
        /// </summary>
        /// <returns></returns>
        public static List<SixnetDataSourceSetting> GetDataSourceSettings()
        {
            using (var client = SixnetDataManager.GetClient(SERVER))
            {
                return client.Query<SixnetDataSourceSetting>(c => c.Id > 0);
            }
        }

        #endregion

        #region 保存数据源

        public static void SaveDataSourceSettings(SixnetDataSourceSetting setting)
        {
            using (var client = SixnetDataManager.GetClient(SERVER))
            {
                if (setting.Id > 0)
                {
                    client.Update(setting);
                }
                else
                {
                    client.Insert(setting);
                }
                client.Commit();
            }
        }

        #endregion

        #region 删除数据源

        /// <summary>
        /// 删除数据源
        /// </summary>
        /// <param name="id"></param>
        public static void DeleteDataSourceSetting(long id)
        {
            using (var client = SixnetDataManager.GetClient(SERVER))
            {
                client.Delete<SixnetDataSourceSetting>(c => c.Id == id);
                client.Commit();
            }
        }

        #endregion

        #region 获取数据源信息

        /// <summary>
        /// 获取数据源信息
        /// </summary>
        /// <param name="id"></param>
        public static SixnetDataSourceSetting GetDataSourceSetting(long id)
        {
            if (id < 1)
            {
                return null;
            }
            using (var client = SixnetDataManager.GetClient(SERVER))
            {
                return client.QueryFirst<SixnetDataSourceSetting>(c => c.Id == id);
            }
        }

        #endregion
    }
}
