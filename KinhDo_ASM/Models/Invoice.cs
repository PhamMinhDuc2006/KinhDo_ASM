using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class Invoice
    {
        [Key]
        [StringLength(10)]
        public string InvoiceID { get; set; }
        [Required, StringLength(10)]
        public string UserID { get; set; }
        [Precision(12, 3)]
        public decimal TotalAmount { get; set; }
        [StringLength(100)]
        public string PayMethod { get; set; }
        [Precision(12, 3)]
        public decimal ShippingFee { get; set; }
        [StringLength(300)]
        public string ShipAddress { get; set; }
        public DateTime? ShippedDate { get; set; }
        [StringLength(100)]
        public string ShipMethod { get; set; }
        public DateTime? DeliveredDate { get; set; }
        [StringLength(500)]
        public string Note { get; set; }
        [StringLength(50)]
        public string StatusIvoice { get; set; }   // Trạng thái hóa đơn
        [StringLength(50)]
        public string ShipStatus { get; set; } // Trạng thái giao hàng
        public User User { get; set; }
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; }
    }
}
