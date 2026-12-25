using Sixnet.MQ;
using Sixnet.MQ.Internal;

namespace SixnetTest.Module.Config.Sys.Permissions
{
    public abstract class PermissionMessage : SixnetQueueMessage, ISixnetInternalQueueMessage
    {
        public string QueueName { get; set; } = SixnetMQ.InternalQueueNames.DataCache;

        public abstract Task<bool> ExecuteAsync();
    }
}
