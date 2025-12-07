
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{
    public class Cart
    {
        [Key]
        public int Id { get; set; }

        // BookID is now nullable - cart can contain either a Book OR a Product
        [Display(Name = "Sách")]
        public int? BookID { get; set; }

        // ProductID is nullable - cart can contain either a Book OR a Product
        [Display(Name = "Sản phẩm")]
        public int? ProductID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        [Display(Name = "Số lượng")]
        public int Quantity { get; set; }

        [Required]
        public string UserId { get; set; }

        // Navigation Properties
        public virtual Book Book { get; set; }
        public virtual Product Product { get; set; }
    }
}
