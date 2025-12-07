using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DA_LTW.Models
{
    public class ProductCategory
    {
        [Key]
        public int ProductCategoryId { get; set; }

        [Required(ErrorMessage = "Tên danh mục không được để trống")]
        [MaxLength(100)]
        [Display(Name = "Tên danh mục")]
        public string Name { get; set; }

        // Navigation property
        public virtual ICollection<Product> Products { get; set; }
    }
}
