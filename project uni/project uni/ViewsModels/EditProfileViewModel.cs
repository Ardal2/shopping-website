using System.ComponentModel.DataAnnotations;

namespace project_uni.ViewsModels
{
    public class EditProfileViewModel
    {
        [Required(ErrorMessage = "نام کاربری الزامی است.")]
        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "ایمیل الزامی است.")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نیست.")]
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "شماره تلفن وارد شده معتبر نیست.")]
        [Display(Name = "شماره تلفن")]
        public string PhoneNumber { get; set; }
        public string Adderss { get; set; }
        public string postcode { get; set; }
        public string City { get; set; }
        public string state { get; set; }
        public string Name { get; set; }
        public string Lasst { get; set; }

        public string ReturnUrl { get; set; }
    }
}

