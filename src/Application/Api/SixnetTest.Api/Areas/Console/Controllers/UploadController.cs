using Microsoft.AspNetCore.Mvc;
using Sixnet.IO;
using Sixnet.Model;
using Sixnet.Web.Mvc.Controllers;
using Sixnet.Web.Security.Authorization;
using Sixnet.Web.Utility;

namespace SixnetTest.Api.Areas.Console.Controllers
{
    /// <summary>
    /// 文件上传
    /// </summary>
    public class UploadController : ConsoleApiBaseController
    {
        /// <summary>
        /// 上传文件
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <returns></returns>
        [HttpPost]
        [Route("upload-file")]
        [IgnoreAuthorize]
        public async Task<SixnetResult<List<SixnetUploadFileResult>>> UploadFileAsync([FromForm] SixnetWebUploadParameter request)
        {
            var uploadResult = await SixnetWebUploader.UploadAsync(request).ConfigureAwait(false);
            if (uploadResult?.Success ?? false)
            {
                return SixnetResult<List<SixnetUploadFileResult>>.SuccessResult(uploadResult.Files);
            }
            return SixnetResult<List<SixnetUploadFileResult>>.FailedResult(uploadResult?.Message, uploadResult?.Code);
        }
    }
}
