using System.ComponentModel.DataAnnotations;

namespace DA_LTW.Models
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        
        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; }
        
        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        [Display(Name = "Email")]
        public string Email { get; set; }
        
        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [MaxLength(20)]
        public string PhoneNumber { get; set; }
        
        [Display(Name = "Họ và tên")]
        [MaxLength(100)]
        public string FullName { get; set; }
        
        [Display(Name = "Địa chỉ")]
        [MaxLength(200)]
        public string Address { get; set; }
    }

    public class ChangePasswordViewModel
    {
        public string UserId { get; set; }
        
        [Display(Name = "Tên đăng nhập")]
        public string UserName { get; set; }
        
        [Required(ErrorMessage = "Mật khẩu mới không được để trống")]
        [StringLength(100, ErrorMessage = "Mật khẩu phải có ít nhất {2} ký tự", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string NewPassword { get; set; }
        
        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu")]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu xác nhận không khớp")]
        public string ConfirmPassword { get; set; }
    }
}
