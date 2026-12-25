namespace SixnetTest.Module.Config.Sys.Permissions
{
    public class InitAllActionPermissionMessage : PermissionMessage
    {
        public override Task<bool> ExecuteAsync()
        {
            return Task.FromResult(true);
        }
    }
}
