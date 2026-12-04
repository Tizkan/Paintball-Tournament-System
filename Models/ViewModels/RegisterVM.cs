using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class RegisterVM
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên.")]
    [Display(Name = "Họ và tên")]
    [MaxLength(100, ErrorMessage = "Họ và tên tối đa 100 ký tự.")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập tên tài khoản.")]
    [Display(Name = "Tài khoản")]
    [MaxLength(50, ErrorMessage = "Tài khoản tối đa 50 ký tự.")]
    public string LoginId { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [Display(Name = "Mật khẩu")]
    [DataType(DataType.Password)]
    [MinLength(6, ErrorMessage = "Mật khẩu tối thiểu 6 ký tự.")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng xác nhận lại mật khẩu.")]
    [Display(Name = "Nhập lại mật khẩu")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Mật khẩu nhập lại không khớp.")]
    public string ConfirmPassword { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [Display(Name = "Email")]
    [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ.")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại.")]
    [Display(Name = "Số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
    public string PhoneNumber { get; set; } = "";
}
