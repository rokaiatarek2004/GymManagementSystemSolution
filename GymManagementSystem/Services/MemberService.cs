using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memeberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepository memeberRepository,IMapper mapper)
        {
            _memeberRepository = memeberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memeberRepository.GetAllMemberAsync(ct);
           return _mapper.Map<IEnumerable<MemberViewModel>>(members);


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memeberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, now,ct);
            if (member is null)
                return null;

            var MemberDetailsToReturn = new MemberDetailsViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Address = $"{member.Address.BuildingNumber}-{member.Address.Street}",
                PlanName = member.MemberSubscriptions.FirstOrDefault()?.Plan?.Name,
                MembershipStartDate=member.MemberSubscriptions.FirstOrDefault()?.StartDate.ToShortDateString(),
                MembershipEndtDate = member.MemberSubscriptions.FirstOrDefault()?.EndDate.ToShortDateString(),
                MembershipStatus = member.MemberSubscriptions.FirstOrDefault()?.Status
            };
            return MemberDetailsToReturn;
        }
    }
}
