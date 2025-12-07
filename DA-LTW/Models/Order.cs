using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace DA_LTW.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        [Display(Name = "Ngày đặt hàng")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime OrderDate { get; set; }

        [Required]
        [Display(Name = "Tổng tiền")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ")]
        public decimal TotalAmount { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Required]
        [MaxLength(500)]
        [Display(Name = "Địa chỉ giao hàng")]
        public string ShippingAddress { get; set; }

        [MaxLength(100)]
        [Display(Name = "Tên người nhận")]
        public string RecipientName { get; set; }

        [MaxLength(20)]
        [Display(Name = "Số điện thoại")]
        public string PhoneNumber { get; set; }

        // Navigation Property
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public Order()
        {
            OrderDate = DateTime.Now;
            Status = "Pending";
            OrderDetails = new List<OrderDetail>();
        }
    }
}
