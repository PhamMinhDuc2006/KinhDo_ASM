using KinhDo_ASM.Models;

namespace KinhDo_ASM.Interface
{
    public interface ICartDetailService
    {
        Task<IEnumerable<CartDetail>> GetAllAsync();
        Task<CartDetail> GetByIdAsync(int id);
        Task AddAsync(CartDetail cartDetail);
        Task UpdateAsync(CartDetail cartDetail);
        Task DeleteAsync(int id);
    }
}
