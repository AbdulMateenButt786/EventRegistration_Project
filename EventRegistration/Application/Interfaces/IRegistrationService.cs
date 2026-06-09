using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IRegistrationService
    {
        Task<Registration> RegisterAsync(string userName, int eventId);

        Task CancelAsync(int registrationId);

        Task<bool> IsRegisteredAsync(string userName, int eventId);
    }
}
