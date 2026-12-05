using GymManagementSystemG01.ViewModels.Memberships;

namespace GymManagementSystemG01.Services.Interfaces
{
    public interface IMembershipService
    {
        Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default);
    }
}