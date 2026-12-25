namespace SixnetTest.Module.Config.Sys.Permissions
{
    /// <summary>
    /// Init user permission message
    /// </summary>
    internal class InitUserPermissionMessage : PermissionMessage
    {
        public List<long> UserIds { get; set; }

        public override async Task<bool> ExecuteAsync()
        {
            await PermissionManager.InitUserPermissionsAsync(UserIds).ConfigureAwait(false);
            return true;
        }
    }
}
