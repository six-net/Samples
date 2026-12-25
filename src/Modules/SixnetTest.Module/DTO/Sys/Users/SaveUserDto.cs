using Sixnet.Mapper;
using Sixnet.Model;
using SixnetTest.Module.Domain.Sys.Users;

namespace SixnetTest.Module.DTO.Sys.Users
{
    /// <summary>
    /// 用户筛选条件
    /// </summary>
    public class SaveUserDto : SixnetSaveDataParameter<UserDto>, ISixnetConfigurable
    {
        /// <summary>
        /// 模型配置
        /// </summary>
        /// <exception cref="NotImplementedException"></exception>
        public void Configure()
        {
            // 对象映射配置
            SixnetMapper.ConfigureMap(cfg =>
            {
                cfg.CreateMap<SaveUserDto, SaveUserParameter>()
                .ForMember(m => m.Address, m => m.MapFrom(ms => ms.Data.Address));
            });
        }
    }
}