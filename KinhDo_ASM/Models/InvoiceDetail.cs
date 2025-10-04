using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class InvoiceDetail
    {
        [Key]
        [StringLength(10)]
        public string InvoiceDetailID { get; set; }
        [Required, StringLength(10)]
        public string InvoiceID { get; set; }
        [Required, StringLength(10)]
        public string VariantID { get; set; }
        public int Quantity { get; set; }
        [Precision(12, 3)]
        public decimal UnitPrice { get; set; }
        [Precision(12, 3)]
        public decimal TotalPrice { get; set; }
        [StringLength(300)]
        public string Note { get; set; }
        [ForeignKey("InvoiceID")]
        public Invoice Invoice { get; set; }
        [ForeignKey("VariantID")]
        public Variant Variant { get; set; }
    }
}
