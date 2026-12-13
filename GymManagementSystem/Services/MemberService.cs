using AutoMapper;
using AutoMapper.Execution;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memeberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepository _memberShipRepository;

        public MemberService(IMemberRepository memeberRepository,IMapper mapper, IMemberShipRepository memberShipRepository)
        {
            _memeberRepository = memeberRepository;
            _mapper = mapper;
            _memberShipRepository = memberShipRepository;
        }

      

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memeberRepository.GetAllAsync(ct);
           return _mapper.Map<IEnumerable<MemberViewModel>>(members);


        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id, CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memeberRepository.GetMemberByIdWithCurrentOrUpcomingMembershipAsync(id, now,ct);
            if (member is null)
                return null;

            
            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);

            if (!isOldEnough)
                return false;

            if (!await _memeberRepository.AnyAsync(m => m.Email == model.Email)) 
            return false;

            if (!await _memeberRepository.AnyAsync(m => m.Phone == model.Phone))
                return false;

            // var member = _mapper.Map<Member>(model);
            var member = _mapper.Map<GymManagementSystem.Entities.Member>(model);


            var result = await _memeberRepository.AddAsync(member, ct);
            return result>0;
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member=await _memeberRepository.FirstOrDefaultAsync(m => m.Id == id);

            return member is null?null: _mapper.Map<UpdateMemberViewModel?>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memeberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct);

            if (member is null)
                return false;

            if (await _memeberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id)) 
                return false;

            if (await _memeberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id))
                return false;

            _mapper.Map(model, member);

            member.UpdatedAt=DateTime.UtcNow;    

            var result = await _memeberRepository.UpdateAsync(ct);
            return result>0;
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memeberRepository.FirstOrDefaultAsync(m => m.Id == id, true, ct);
            if ( member is null)
                return false;


            if(await _memberShipRepository.AnyAsync(ms=>ms.MemberId==id&& ms.EndDate>DateTime.Now,ct))
                return false;


            var result = await _memeberRepository.DeleteAsync(member, ct);
            return result>0;
        }
    }
}
