using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using project_uni.ViewsModels;
using System;
using project_uni.Areas.Identity.Data;
using project_uni.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using project_uni.Models;
using System.Net.Mail;
using System.Net;
using Microsoft.EntityFrameworkCore;
namespace project_uni.Controllers


{
    public class AccountController : Controller
    {
        project_uniDB DB;
        UserManager<ApplicationUser> userManager;
        SignInManager<ApplicationUser> signInManager;
        private ApplicationUser user;
        private object model;
        private object models;

        public AccountController(project_uniDB DB, SignInManager<ApplicationUser> signInManager, UserManager<ApplicationUser> userManager)
        {
            this.DB = DB;
            this.signInManager = signInManager;
            this.userManager = userManager;
        }
        public IActionResult singin()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignInConfirm(SignInViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "لطفاً اطلاعات را به درستی وارد کنید.";
                return RedirectToAction("Index", "Home");
            }

            var user = await userManager.FindByNameAsync(model.UserName);
            if (user != null)
            {
                var result = await signInManager.PasswordSignInAsync(user, model.Password, model.IsRememebr, lockoutOnFailure: true);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "با موفقیت وارد شدید.";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["ErrorMessage"] = "نام کاربری یا رمز عبور اشتباه است.";
                    return RedirectToAction("singin", "Account");
                }
            }

            TempData["ErrorMessage"] = "کاربری با این مشخصات یافت نشد.";
            return RedirectToAction("singin", "Account");
        }
        public async Task<IActionResult> Logout(SignInViewModel model)
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");           
        }


        public IActionResult my ()
        {
            return View();
        }
        public async Task<IActionResult> DashbordAsync()
        {
            // دریافت کاربر فعلی
            var user = await userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Signin", "Account");
            }

            List<Order> orders;

            // بررسی شماره تلفن
            if (user.PhoneNumber == "09300553526")
            {
                // دریافت تمام سفارشات
                orders = DB.Orders
                    .Include(x => x.OrderItems)
                    .ThenInclude(x => x.Product) // شامل اطلاعات محصولات
                    .ToList();
            }
            else
            {
                // دریافت سفارشات مرتبط با کاربر فعلی
                orders = DB.Orders
                    .Where(x => x.UserID == user.Id)
                    .Include(x => x.OrderItems)
                    .ThenInclude(x => x.Product) // شامل اطلاعات محصولات
                    .ToList();
            }

            ViewData["Orders"] = orders;

            return View(user); // می‌توانید یک ViewModel استفاده کنید
        }

        public IActionResult singup()
        {

            return View();
        }
      
        public async Task<IActionResult> SignUpConfirm(SingUpViewModels model)
        {
            // بررسی اعتبار مدل
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "لطفاً تمام فیلدها را به درستی وارد کنید.";
                return View("Singup", model);
            }

            // ایجاد شیء کاربر جدید
            var user = new ApplicationUser
            {
                UserName = model.UserName,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,       // تأیید ایمیل به صورت دستی
                PhoneNumberConfirmed = true  // تأیید شماره تلفن به صورت دستی
            };

            // تلاش برای ثبت‌نام کاربر
            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // وارد کردن کاربر به سیستم در صورت موفقیت
                await signInManager.SignInAsync(user, isPersistent: false);

                // پیام موفقیت و هدایت به صفحه اصلی
                TempData["SuccessMessage"] = "ثبت‌نام با موفقیت انجام شد!";
                return RedirectToAction("Index", "Home");
            }

            // در صورت بروز خطا، پیام‌های خطا را به ModelState اضافه می‌کنیم
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            // در نهایت، فرم ثبت‌نام را با پیام‌های خطا دوباره به کاربر نمایش می‌دهیم
            TempData["ErrorMessage"] = "ثبت‌نام ناموفق. لطفاً اطلاعات را بررسی کنید.";
            return View("Singup", model);
        }
        public IActionResult Email()
        {
            return View();
        }

        // پردازش فرم فراموشی رمز عبور
        [HttpPost]
        public async Task <IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = GetUserByEmail(model.Email); // تابعی برای دریافت کاربر

                if (user != null)
                {
                    // ارسال لینک بازنشانی رمز عبور به ایمیل کاربر
                    SendEmail(model.Email, "لینک بازنشانی رمز عبور");
                }
                else
                {
                    // کاربر وجود ندارد، ایجاد یک رمز عبور جدید
                    string newPassword = GenerateRandomPassword();
                    CreateUser(model.Email, newPassword); // تابعی برای ایجاد کاربر جدید
                    SendEmail(model.Email, $"رمز عبور جدید شما: {newPassword}");
                }

                ViewBag.Message = "لینک یا رمز عبور جدید به ایمیل شما ارسال شد.";
                return View();
            }
            return View(models);
        }

        private void SendEmail(string email, string resetToken)
        {
            var fromAddress = new MailAddress("ardalancenter@gmail.com", "Ardalan");
            var toAddress = new MailAddress(email);
            const string fromPassword = "ARDALANVAFEINEMATOLLAHI";
            const string subject = "بازنشانی رمز عبور";
            string body = $"برای بازنشانی رمز عبور، لطفاً به این لینک مراجعه کنید: " +
                          $"https://yourdomain.com/Account/ResetPassword?token={resetToken}";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }

        private User GetUserByEmail(string email)
        {
            using (var context = new project_uniDB())
            {
                return context.Users.FirstOrDefault(u => u.Email == email);
            }
        }

        private void CreateUser(string UserName, string password)
        {
            using (var context = new project_uniDB())
            {
                var newUser = new User
                {
                    Email = UserName,
                    Password = HashPassword(password), // تابعی برای هش کردن پسورد
                                                    // سایر مشخصات کاربر
                };
                context.Users.Add(newUser);
                context.SaveChanges();
            }
        }

        private string HashPassword(string password)
        {
            throw new NotImplementedException();
        }

        private string GenerateRandomPassword()
        {
            // تولید یک رمز عبور تصادفی
            return Guid.NewGuid().ToString().Substring(0, 8); // رمز عبور 8 کاراکتری
        }

    }


}


