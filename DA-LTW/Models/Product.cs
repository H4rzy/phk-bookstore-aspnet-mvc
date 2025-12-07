using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DA_LTW.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tên sản phẩm")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Danh mục sản phẩm không được để trống")]
        [Display(Name = "Danh mục sản phẩm")]
        public int ProductCategoryId { get; set; }

        [ForeignKey("ProductCategoryId")]
        public virtual ProductCategory Category { get; set; }

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [Display(Name = "Giá")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        [MaxLength(500)]
        [Display(Name = "Hình ảnh")]
        public string Image { get; set; }

        [MaxLength(2000)]
        [Display(Name = "Mô tả")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }

        [Required(ErrorMessage = "Số lượng tồn kho không được để trống")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
        [Display(Name = "Tồn kho")]
        public int Stock { get; set; }

        [Display(Name = "Thương hiệu")]
        public int? BrandID { get; set; }

        [ForeignKey("BrandID")]
        public virtual ProductBrand Brand { get; set; }

        [Display(Name = "Ngày tạo")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Đang bán")]
        public bool IsActive { get; set; }

        // Discount properties (optional)
        [Range(0, 99, ErrorMessage = "Phần trăm giảm giá phải từ 0% đến 99%")]
        [Display(Name = "Phần trăm giảm giá (%)")]
        public int? DiscountPercent { get; set; }

        // Computed property for discounted price
        [NotMapped]
        public decimal FinalPrice
        {
            get
            {
                if (DiscountPercent.HasValue && DiscountPercent > 0)
                {
                    return Price * (100 - DiscountPercent.Value) / 100;
                }
                return Price;
            }
        }

        [NotMapped]
        public bool HasDiscount => DiscountPercent.HasValue && DiscountPercent > 0;
    }
}
