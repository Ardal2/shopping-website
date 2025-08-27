using System.ComponentModel.DataAnnotations;

namespace project_uni.ViewsModels
{
    public class ForgotPasswordViewModel
    {
        
        
            [Required(ErrorMessage = "لطفاً ایمیل خود را وارد کنید.")]
            [EmailAddress(ErrorMessage = "لطفاً یک ایمیل معتبر وارد کنید.")]
            public string Email { get; set; }
        
    }
}
