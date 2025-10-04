using KinhDo_ASM.Models;


namespace KinhDo_ASM.Interface
{
    public interface IInvoiceDetailService
    {
        Task<IEnumerable<InvoiceDetail>> GetAllAsync();
        Task<InvoiceDetail> GetByIdAsync(int id);
        Task AddAsync(InvoiceDetail invoiceDetail);
        Task UpdateAsync(InvoiceDetail invoiceDetail);
        Task DeleteAsync(int id);
    }
}
