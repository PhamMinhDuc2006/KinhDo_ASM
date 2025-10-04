using KinhDo_ASM.Models;
using KinhDo_ASM.Interface; 
using Microsoft.EntityFrameworkCore;

namespace KinhDo_ASM.Service
{
    public class CartDetailService : ICartDetailService
    {
        private readonly MoonlightBakeDbContext _context;
        public CartDetailService(MoonlightBakeDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CartDetail>> GetAllAsync()
        {
            return await _context.CartDetails.ToListAsync();
        }
        public async Task<CartDetail> GetByIdAsync(int id)
        {
            return await _context.CartDetails.FindAsync(id);
        }
        public async Task AddAsync(CartDetail cartDetail)
        {
            _context.CartDetails.Add(cartDetail);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(CartDetail cartDetail)
        {
            _context.CartDetails.Update(cartDetail);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var cartDetail = await _context.CartDetails.FindAsync(id);
            if (cartDetail != null)
            {
                _context.CartDetails.Remove(cartDetail);
                await _context.SaveChangesAsync();
            }
        }
    }
}
