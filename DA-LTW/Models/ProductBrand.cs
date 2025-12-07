using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DA_LTW.Models
{
    public class ProductBrand
    {
        [Key]
        public int BrandID { get; set; }

        [Required(ErrorMessage = "Tên thương hiệu không được để trống")]
        [MaxLength(100)]
        [Display(Name = "Tên thương hiệu")]
        public string Name { get; set; }

        [MaxLength(500)]
        [Display(Name = "Logo thương hiệu")]
        public string Image { get; set; }

        [Display(Name = "Ngày tạo")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Đang hoạt động")]
        public bool IsActive { get; set; }

        // Navigation property
        public virtual ICollection<Product> Products { get; set; }
    }
}
