using Sixnet.Model;
using SixnetTest.Module.Config.Sys.Permissions;

namespace SixnetTest.Module.Config.Sys
{
    public class SysModule : ISixnetConfigurable, ISixnetInitializable
    {
        /// <summary>
        /// 配置Sys模块
        /// </summary>
        public void Configure()
        {
        }

        /// <summary>
        /// 初始化
        /// </summary>
        public void Init()
        {
            // 初始化所有权限
            PermissionManager.InitAllPermissions();
        }
    }
}
