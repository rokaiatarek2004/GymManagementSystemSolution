using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.ViewModels.MemberViewModels;
using Microsoft.Extensions.Options;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            CreateMap<Member, MemberViewModel>();
                
        }

    }
}
