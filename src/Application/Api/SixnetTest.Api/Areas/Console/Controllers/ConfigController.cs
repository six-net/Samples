using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Sixnet.Security.Cryptography;
using SixnetTest.Models;

namespace SixnetTest.Api.Areas.Console.Controllers
{
    /// <summary>
    /// 配置管理
    /// </summary>
    public class ConfigController(IOptionsMonitor<SixnetRsaOptions> rsaOptions) : ConsoleApiBaseController
    {
        #region 获取应用配置

        /// <summary>
        /// 获取应用配置
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("app")]
        [AllowAnonymous]
        public AppConfigData GetAppConfig()
        {
            return new AppConfigData()
            {
                CryptographyKey = rsaOptions.CurrentValue.PublicKey
            };
        }

        #endregion
    }
}
