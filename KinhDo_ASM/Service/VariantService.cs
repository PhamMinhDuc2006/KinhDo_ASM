using KinhDo_ASM.Models;
using KinhDo_ASM.Interface;
using Microsoft.EntityFrameworkCore;
namespace KinhDo_ASM.Service
{
    public class VariantService : IVariantService
    {
        private readonly MoonlightBakeDbContext _context;
        public VariantService(MoonlightBakeDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Variant>> GetAllAsync()
        {
            return await _context.Variants.ToListAsync();
        }
        public async Task<Variant> GetByIdAsync(int id)
        {
            return await _context.Variants.FindAsync(id);
        }
        public async Task AddAsync(Variant variant)
        {
            _context.Variants.Add(variant);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Variant variant)
        {
            _context.Variants.Update(variant);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var variant = await _context.Variants.FindAsync(id);
            if (variant != null)
            {
                _context.Variants.Remove(variant);
                await _context.SaveChangesAsync();
            }
        }
    }
}
