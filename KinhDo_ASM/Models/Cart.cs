using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace KinhDo_ASM.Models
{
    public class Cart
    {
        [Key]
        [StringLength(10)]
        public string CartID { get; set; }
        [Required, StringLength(10)]
        public string UserID { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        [Precision(12, 3)]
        public decimal TotalAmount { get; set; }
        public bool Status { get; set; } = true;
        [ForeignKey("UserID")]
        public User User { get; set; }
        public ICollection<CartDetail> CartDetails { get; set; }
    }
}
