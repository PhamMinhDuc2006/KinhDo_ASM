using System.ComponentModel.DataAnnotations;

namespace KinhDo_ASM.Models
{
    public class Supplier
    {
        [Key]
        [StringLength(10)]
        public string SupplierID { get; set; }
        [Required, StringLength(200)]
        public string SupplierName { get; set; }
        public bool Status { get; set; } = true;
        [StringLength(250)]
        public string Description { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
