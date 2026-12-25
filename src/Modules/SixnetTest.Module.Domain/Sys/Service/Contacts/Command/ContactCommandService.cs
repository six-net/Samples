using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sixnet.Development.Domain.Service;
using SixnetTest.Module.Entities.Sys;

namespace SixnetTest.Module.Domain.Sys.Service.Contacts.Command
{
    /// <summary>
    /// 联系人业务服务
    /// </summary>
    public class ContactCommandService : SixnetBaseCommandService<Contact>, IContactCommandService
    {
    }
}
