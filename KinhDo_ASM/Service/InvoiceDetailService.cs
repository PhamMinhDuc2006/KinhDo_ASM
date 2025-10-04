using KinhDo_ASM.Models;
using KinhDo_ASM.Interface;
using Microsoft.EntityFrameworkCore;
namespace KinhDo_ASM.Service
{
    public class InvoiceDetailService : IInvoiceDetailService
    {
        private readonly MoonlightBakeDbContext _context;
        public InvoiceDetailService(MoonlightBakeDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<InvoiceDetail>> GetAllAsync()
        {
            return await _context.InvoiceDetails.ToListAsync();
        }
        public async Task<InvoiceDetail> GetByIdAsync(int id)
        {
            return await _context.InvoiceDetails.FindAsync(id);
        }
        public async Task AddAsync(InvoiceDetail invoiceDetail)
        {
            _context.InvoiceDetails.Add(invoiceDetail);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(InvoiceDetail invoiceDetail)
        {
            _context.InvoiceDetails.Update(invoiceDetail);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteAsync(int id)
        {
            var invoiceDetail = await _context.InvoiceDetails.FindAsync(id);
            if (invoiceDetail != null)
            {
                _context.InvoiceDetails.Remove(invoiceDetail);
                await _context.SaveChangesAsync();
            }
        }
    }
}
