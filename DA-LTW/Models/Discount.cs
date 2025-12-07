using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DA_LTW.Models
{
    public class Discount
    {
        [Key]
        public int DiscountID { get; set; }

        [Display(Name = "Sách")]
        public int? BookID { get; set; }

        [Required(ErrorMessage = "Phần trăm giảm giá không được để trống")]
        [Range(1, 99, ErrorMessage = "Phần trăm giảm giá phải từ 1% đến 99%")]
        [Display(Name = "Phần trăm giảm giá (%)")]
        public int DiscountPercent { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày bắt đầu")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày kết thúc")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime EndDate { get; set; }

        [Display(Name = "Có hiệu lực")]
        public bool IsActive { get; set; }

        // Navigation Property
        [ForeignKey("BookID")]
        public virtual Book Book { get; set; }

        // Computed property to check if discount is currently valid
        [NotMapped]
        public bool IsCurrentlyValid
        {
            get
            {
                var now = DateTime.Now;
                return IsActive && now >= StartDate && now <= EndDate;
            }
        }

        // Method to get discounted price
        public decimal GetDiscountedPrice(decimal originalPrice)
        {
            return originalPrice * (100 - DiscountPercent) / 100;
        }
    }
}
