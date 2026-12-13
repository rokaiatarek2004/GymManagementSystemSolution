using AutoMapper;
//using AutoMapper.Execution;
using GymManagementSystem.ViewModels.MemberViewModels;
using GymManagementSystem.Entities;
using Microsoft.Extensions.Options;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile:Profile
    {

        public MappingProfile()
        {
            MapMeber();

        }

        private void MapMeber()
        {
            CreateMap<Member, MemberViewModel>();

            CreateMap<Member, MemberDetailsViewModel>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}-{src.Address.Street}-{src.Address.City}"))
               .ForMember(dest => dest.PlanName, Options => Options.MapFrom(src => src.MemberSubscriptions.Select(ms => ms.Plan.Name).FirstOrDefault()))
               .ForMember(dest => dest.MembershipStartDate, Options => Options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
               .ForMember(dest => dest.MembershipEndtDate, Options => Options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
               .ForMember(dest => dest.MembershipStatus, Options => Options.MapFrom(src => src.MemberSubscriptions.Any() ? src.MemberSubscriptions.First().Status : null));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, options => options.MapFrom(src => new Address()
          {
             BuildingNumber = src.BuildingNumber,
             City = src.City,
             Street = src.Street
          }));


            CreateMap<Member, UpdateMemberViewModel>()
              .ForMember(dest => dest.BuildingNumber, options => options.MapFrom(src => src.Address.BuildingNumber))
              .ForMember(dest => dest.City, options => options.MapFrom(src => src.Address.City))
              .ForMember(dest => dest.Street, options => options.MapFrom(src => src.Address.Street));


            CreateMap<UpdateMemberViewModel, Member>()
               .AfterMap((src, dest) =>
               {
                 dest.Address.City = src.City;
                 dest.Address.BuildingNumber = src.BuildingNumber;
                 dest.Address.Street = src.Street;
                });

        }
    }
}
