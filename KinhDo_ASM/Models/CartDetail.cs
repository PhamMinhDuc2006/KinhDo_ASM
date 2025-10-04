using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class CartDetail
    {
        [Key]
        [StringLength(10)]
        public string CartDetailID { get; set; }
        [Required, StringLength(10)]
        public string CartID { get; set; }
        [Required, StringLength(10)]
        public string VariantID { get; set; }
        public int Quantity { get; set; }
        [Precision(12, 3)]
        public decimal UnitPrice { get; set; }
        [Precision(12, 3)]
        public decimal TotalPrice { get; set; }
        [ForeignKey("CartID")]
        public Cart Cart { get; set; }
        [ForeignKey("VariantID")]
        public Variant Variant { get; set; }
    }
}
