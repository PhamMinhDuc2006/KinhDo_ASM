using System.ComponentModel.DataAnnotations;

namespace KinhDo_ASM.Models
{
    public class Role
    {
        [Key]
        [StringLength(10)]
        public string RoleID { get; set; }
        [Required, StringLength(100)]
        public string RoleName { get; set; }
        public bool Status { get; set; } = true;
        public ICollection<User> Users { get; set; }
    }
}
