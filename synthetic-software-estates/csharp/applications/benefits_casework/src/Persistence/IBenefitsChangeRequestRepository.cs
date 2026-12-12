using Meridian.Benefits.Domain;

namespace Meridian.Benefits.Persistence
{
    public interface IBenefitsChangeRequestRepository
    {
        BenefitsChangeRequest Find(string reference);
        BenefitsChangeRequest GetOrCreate(BenefitsChangeRequest request);
    }
}
