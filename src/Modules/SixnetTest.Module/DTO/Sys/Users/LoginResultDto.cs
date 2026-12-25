using SixnetTest.Module.Domain.Sys.Users;

namespace SixnetTest.Module.DTO.Sys.Users
{
    public class LoginResultDto : LoginResult
    {
        /// <summary>
        /// Gets or sets the user role ids
        /// </summary>
        public List<long> RoleIds { get; set; }
    }
}
