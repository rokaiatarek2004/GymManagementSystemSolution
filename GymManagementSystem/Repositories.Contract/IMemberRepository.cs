using GymManagementSystem.Entities;
using Microsoft.AspNetCore.SignalR.Protocol;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IMemberRepository:IGenericRepository<Member>
    {


        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);




    }
}
