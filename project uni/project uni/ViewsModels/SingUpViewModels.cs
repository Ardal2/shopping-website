using System.ComponentModel.DataAnnotations;

namespace project_uni.ViewsModels
{
    public class SingUpViewModels
    {
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        [RegularExpression(@"^[a-zA-Z]+$", ErrorMessage = "نام کاربری باید فقط شامل حروف انگلیسی باشد.")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }
        [Required(ErrorMessage ="وارد کردن شماره موبایل الزامی است")]
        [RegularExpression(@"^\d{11}$", ErrorMessage = "شماره موبایل باید 11 رقمی باشد.")]
        public string PhoneNumber { get; set; }
        [Required(ErrorMessage = "وارد کردن رمز عبور الزامی است")]
        [StringLength(100, MinimumLength = 6,ErrorMessage ="حداقل 6 کارکتر وارد شود")]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[a-zA-Z0-9]+$", ErrorMessage = "پسورد باید شامل حداقل یک حرف بزرگ، یک حرف کوچک و یک عدد باشد.")]
        [Display(Name = "رمز عبور")]
        public string Password { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "رمز عبور را دوباره وارد کنید")]
        [Display(Name = "تأیید رمز عبور")]
        [Compare("Password", ErrorMessage = "رمز عبور و تأیید آن یکسان نیستند")]
        public string RepeatPassword { get; set; }
    }
}
