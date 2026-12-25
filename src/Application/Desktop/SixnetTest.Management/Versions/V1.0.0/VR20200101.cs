// "Company © 2025. All rights reserved."

namespace SixnetTest.Management.Versions.V1._0._0
{
    public class VR20200101 : AppBaseDatabaseUpdateRecord<VR20200101>
    {
        public override Version Version { get; set; } = new Version(1, 0, 0);
        public override string Note { get; set; } = "初始化数据库结构";
        public override long Id { get; set; } = 20200101;

        #region 执行更新

        /// <summary>
        /// 执行更新
        /// </summary>
        /// <returns></returns>
        protected override async Task ExecuteUpdateAsync()
        {
            // 初始所有已创建的实体表
            await DeleteAllEntityTablesAsync().ConfigureAwait(false);
            // 重新创建所有实体表
            await CreateAllEntityTablesAsync().ConfigureAwait(false);
        } 

        #endregion

        #region 实体表结构

        /// <summary>
        /// 创建所有实体表
        /// </summary>
        /// <returns></returns>
        async Task CreateAllEntityTablesAsync()
        {
            ReportMessage("创建所有实体表");
            await DataClient.CreateAllEntityTablesAsync().ConfigureAwait(false);
        }

        /// <summary>
        /// 删除所有实体表
        /// </summary>
        /// <returns></returns>
        async Task DeleteAllEntityTablesAsync()
        {
            ReportMessage("删除所有实体表");
            await DataClient.DeleteAllEntityTablesAsync().ConfigureAwait(false);
        }

        #endregion
    }
}
