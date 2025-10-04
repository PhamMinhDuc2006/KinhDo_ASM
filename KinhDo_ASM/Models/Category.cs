using System.ComponentModel.DataAnnotations;

namespace KinhDo_ASM.Models
{
    public class Category
    {
        [Key]
        [StringLength(10)]
        public string CategoryID { get; set; }
        [Required, StringLength(150)]
        public string CategoryName { get; set; }
        public bool Status { get; set; } = true;
        [StringLength(250)]
        public string Description { get; set; }
        public ICollection<Product> Products { get; set; }
    }
}
