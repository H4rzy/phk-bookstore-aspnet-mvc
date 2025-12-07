using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{

    public class PriceDivisibleBy100Attribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext ctx)
        {
            if (value != null)
            {
                decimal price;
                if (decimal.TryParse(value.ToString(), out price))
                {
                    if (price % 100 != 0)
                    {
                        return new ValidationResult("Giá sách phải chia hết cho 100");
                    }
                }
            }
            return ValidationResult.Success;
        }
    }

    public class Book
    {
        [Key]
        public int BookID { get; set; }

        [Required(ErrorMessage = "Tiêu đề sách không được để trống")]
        [MaxLength(200)]
        [Display(Name = "Tiêu đề")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Giá không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        [PriceDivisibleBy100]
        [Display(Name = "Giá")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ", ApplyFormatInEditMode = false)]
        public decimal Price { get; set; }

        [MaxLength(250)]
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

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Ngày xuất bản")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy}", ApplyFormatInEditMode = true)]
        public DateTime PublicationDate { get; set; }

        [MaxLength(30)]
        [Display(Name = "ISBN")]
        public string ISBN { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn tác giả")]
        [Display(Name = "Tác giả")]
        public int AuthorID { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn thể loại")]
        [Display(Name = "Thể loại")]
        public int CategoryId { get; set; }

        [Display(Name = "Thể loại sách")]
        public int? GenreId { get; set; }

        // Navigation Properties
        public virtual Category Category { get; set; }
        public virtual Author Author { get; set; }
        public virtual BookGenre Genre { get; set; }
        public virtual ICollection<Discount> Discounts { get; set; }

        // Computed properties for active discount
        [NotMapped]
        public int DiscountPercent
        {
            get
            {
                if (Discounts != null && Discounts.Any())
                {
                    var activeDiscount = Discounts
                        .Where(d => d.StartDate <= DateTime.Now && d.EndDate >= DateTime.Now)
                        .OrderByDescending(d => d.DiscountPercent)
                        .FirstOrDefault();
                    return activeDiscount?.DiscountPercent ?? 0;
                }
                return 0;
            }
        }

        [NotMapped]
        public decimal FinalPrice
        {
            get
            {
                if (DiscountPercent > 0)
                {
                    return Price * (100 - DiscountPercent) / 100;
                }
                return Price;
            }
        }

        [NotMapped]
        public bool HasDiscount => DiscountPercent > 0;
    }

}
