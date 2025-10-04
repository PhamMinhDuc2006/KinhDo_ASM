using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KinhDo_ASM.Models
{
    public class User
    {
        [Key]
        [StringLength(10)]
        public string UserID { get; set; }
        [Required, StringLength(10)]
        public string AccountID { get; set; }   // Theo ERD
        [Required, StringLength(150)]
        public string FullName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [StringLength(10)]
        public string Gender { get; set; }
        [StringLength(13)]
        public string Phone { get; set; }
        [Required, StringLength(50)]
        public string Email { get; set; }
        [StringLength(250)]
        public string Address { get; set; }
        public bool Status { get; set; } = true;
        public DateTime RegisterDate { get; set; } = DateTime.Now;
        [Required, StringLength(10)]
        public string RoleID { get; set; }
        [ForeignKey("RoleID")]
        public Role Role { get; set; }
        public ICollection<Cart> Carts { get; set; }
        public ICollection<Invoice> Invoices { get; set; }
    }
}
