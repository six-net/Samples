namespace SixnetTest.Module.Config.Sys.Permissions
{
    /// <summary>
    /// Init action permission message
    /// </summary>
    internal class InitActionPermissionMessage : PermissionMessage
    {
        /// <summary>
        /// Action Ids
        /// </summary>
        public List<long> ActionIds { get; set; }

        public override Task<bool> ExecuteAsync()
        {
            return Task.FromResult(true);
        }
    }
}
