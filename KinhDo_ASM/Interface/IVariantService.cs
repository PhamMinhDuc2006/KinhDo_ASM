using KinhDo_ASM.Models;

namespace KinhDo_ASM.Interface
{
    public interface IVariantService
    {
        Task<IEnumerable<Variant>> GetAllAsync();
        Task<Variant> GetByIdAsync(int id);
        Task AddAsync(Variant variant);
        Task UpdateAsync(Variant variant);
        Task DeleteAsync(int id);
    }
}
