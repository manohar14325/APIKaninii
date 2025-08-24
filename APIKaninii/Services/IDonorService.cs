using APIKaninii.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace APIKaninii.Services
{
    public interface IDonorService
    {
        // Registration returns a UserDto (profile); authentication returns token response.
        Task<UserDto> RegisterAsync(RegisterDto dto);
        Task<TokenResponseDto> AuthenticateAsync(LoginDto dto);

        Task<UserDto?> GetByIdAsync(int id);
        Task<IEnumerable<UserDto>> SearchAsync(string? q = null);

        Task<decimal> GetTotalDonatedAsync(int donorId);
        Task<int> GetDonationCountAsync(int donorId);

        Task<IEnumerable<UserDto>> GetTopDonorsAsync(int topN = 10);
    }
}
