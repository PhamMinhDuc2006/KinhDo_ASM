using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class Variant
    {
        [Key]
        [StringLength(10)]
        public string VariantID { get; set; }
        [Required, StringLength(10)]
        public string ProductID { get; set; }
        [Required, StringLength(200)]
        public string VariantName { get; set; }
        [Precision(12, 3)]
        public decimal UnitPrice { get; set; }
        public int Stock { get; set; }
        [StringLength(500)]
        public string ImageURL { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public bool Status { get; set; } = true;
        [ForeignKey("ProductID")]
        public Product Product { get; set; }
        public ICollection<CartDetail> CartDetails { get; set; }
        public ICollection<InvoiceDetail> InvoiceDetails { get; set; }
    }
}
