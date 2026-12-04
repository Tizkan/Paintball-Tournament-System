using System.ComponentModel.DataAnnotations;

namespace Paintball.Web.Models.ViewModels;

public class LoginVM
{
    [Required(ErrorMessage = "Nhập tên đăng nhập.")] public string LoginId { get; set; } = "";
    [Required(ErrorMessage = "Nhập mật khẩu."), DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}