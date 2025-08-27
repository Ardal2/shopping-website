using System.ComponentModel.DataAnnotations;

namespace project_uni.ViewsModels
{
    public class SignInViewModel
    {
        [Required(ErrorMessage = "نام کاربری الزامی است.")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "رمز عبور الزامی است.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public bool IsRememebr { get; set; } // گزینه "مرا به خاطر بسپار"
    }
}
