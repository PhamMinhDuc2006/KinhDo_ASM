using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class Product
    {
        [Key]
        [StringLength(10)]
        public string ProductID { get; set; }
        [Required, StringLength(10)]
        public string CategoryID { get; set; }
        [Required, StringLength(10)]
        public string SupplierID { get; set; }
        [Required, StringLength(200)]
        public string ProductName { get; set; }
        [Precision(12, 3)]
        public decimal UnitPrice { get; set; }
        [StringLength(500)]
        public string Description { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public bool Status { get; set; } = true;
        [ForeignKey("CategoryID")]
        public Category Category { get; set; }
        [ForeignKey("SupplierID")]
        public Supplier Supplier { get; set; }
        public ICollection<Variant> Variants { get; set; }
    }
}
