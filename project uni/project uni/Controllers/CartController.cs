using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using project_uni.ViewsModels;
using System;
using project_uni.Areas.Identity.Data;
using project_uni.Data;
using Microsoft.AspNetCore.Identity;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using project_uni.Models;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.CodeAnalysis;

namespace project_uni.Controllers

{
    public class CartController : Controller
    {
        project_uniDB DB;
        UserManager<ApplicationUser> userManager;
        public CartController(project_uniDB _DB, UserManager<ApplicationUser> userManager)
        {
            DB = _DB;
            this.userManager = userManager;
        }

        // متد برای مشاهده سبد خرید
        public async Task<IActionResult> show()
        {



            var user = await userManager.FindByNameAsync(User.Identity.Name);

            var cart = DB.Carts.FirstOrDefault(x => x.UserID == user.Id);
            var cartItem = DB.CartItems.Where(x => x.CartID == cart.ID).Include(x => x.Product).ThenInclude(p=>p.productImages).ToList();
            
            return View(cartItem);
           

        }

        public async Task<IActionResult> wishlistAsync()
        {
			var user = await userManager.FindByNameAsync(User.Identity.Name);

			var wishlist = DB.Wishlists.FirstOrDefault(y => y.UserID == user.Id);
			var wishlistItems = DB.WishlistItems.Where(y => y.WishlistID == wishlist.ID).Include(y => y.Product).ThenInclude(b=>b.productImages).ToList();
			return View(wishlistItems);
		}
        public async Task<IActionResult> OrderDetails(int orderId)
        {
            var order = await DB.Orders
     .Include(o => o.OrderItems)
     .ThenInclude(oi => oi.Product)
     .FirstOrDefaultAsync(o => o.ID == orderId);

            if (order == null)
            {
                return NotFound("سفارش پیدا نشد.");
            }

            return View(order);

        }

        public IActionResult Addproduct()
        {
            return View();
        }
        public async Task<IActionResult> Shopcomfirm(ShopViewModel models)
        {

            if (!ModelState.IsValid)
            {
                // 2. اگر داده‌ها معتبر نباشند، فرم را دوباره با پیام‌های خطا به کاربر نمایش می‌دهد.
                return View(models);
            }

            // 3. یک شیء از کلاس ApplicationUser ایجاد می‌کند و اطلاعات وارد شده توسط کاربر (ایمیل، شماره تلفن و ...) را در آن قرار می‌دهد.
            var user = new ApplicationUser
            {
                Adderss = models.Adderss,
                //Email = models.Email,
                Name = models.Name,
                state = models.state,       // 
                City = models.City,
                postcode = models.postcode,
                Lasst = models.Lasst // تأیید شماره تلفن به صورت دستی در اینجا انجام شده است.
            };

            // 4. بررسی می‌کند که آیا شیء کاربر (user) ایجاد شده یا نه. اگر به هر دلیلی شیء user مقدار null باشد، یک استثناء (Exception) ایجاد می‌شود.




            // 10. در نهایت، اگر مشکلی وجود داشت و ثبت‌نام موفق نبود، فرم ثبت‌نام را با خطاهای موجود دوباره به کاربر نمایش می‌دهد.
            return View(models);
        }
  
        public async Task<IActionResult> AddToCart(int id, int ProductID, int quantity = 1)
        {
            if (id == 0)
            {
                return Content("حطا در ارسال اطلاعات کالا");
            }
            var user = await userManager.FindByNameAsync(User.Identity.Name);

            if (user != null)
            {
                var cart = DB.Carts.SingleOrDefault(x => x.UserID == user.Id);
                if (cart == null)
                {
                    Cart newCart = new Cart();
                    newCart.UserID = user.Id;
                    DB.Carts.Add(newCart);
                    DB.SaveChanges();
                }

                cart = DB.Carts.SingleOrDefault(x => x.UserID == user.Id);
                var cartItem = DB.CartItems.FirstOrDefault(ci => ci.ProductID == id);

                if (cartItem == null)
                {
                    cartItem = new CartItem();
                    cartItem.ProductID = id;
                    cartItem.CartID = cart.ID;
                    cartItem.Quantity = quantity;
                    

                    DB.CartItems.Add(cartItem);
                }
                else
                {
                    cartItem.Quantity += quantity;
                    DB.CartItems.Update(cartItem);
                }


                DB.SaveChanges();

            }
            else
            {
                TempData["ErrorMessage"] = "ابتدا وارد حساب کاربری شوید";
                return RedirectToAction("ShowProduct", "Shop");
            }
            TempData["SuccessMessage"] = "عملیات با موفقیت انجام شد";
            return RedirectToAction("ShowProduct", "Shop");


        }
        public async Task<IActionResult> RemoveFromCart(int ProductID)
        {
            var user = await userManager.FindByNameAsync(User.Identity.Name);
            

            var cartItem = DB.CartItems.SingleOrDefault(x => x.ID == ProductID);
            

            if (cartItem == null)
            {
                return Content("Item not found");
            }
            DB.CartItems.Remove(cartItem);

            if (DB.SaveChanges() == 1)
            {
                TempData["ErrorMessage"] = "حذف شد";
                return RedirectToAction("Show", "Cart");
            }
            else
            {
                return Content("Error");
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateQuantityAjax([FromBody] UpdateQuantityRequest request)
        {
            if (request.Quantity <= 0)
            {
                return BadRequest("تعداد باید بزرگتر از صفر باشد.");
            }

            var cartItem = await DB.CartItems.FindAsync(request.CartItemId);
            if (cartItem == null)
            {
                return NotFound("آیتم مورد نظر در سبد خرید یافت نشد.");
            }

            cartItem.Quantity = request.Quantity;
            await DB.SaveChangesAsync();

            // بازگشت مجموع قیمت کل
            var totalPrice = await DB.CartItems
                .Where(ci => ci.CartID == cartItem.CartID)
                .SumAsync(ci => ci.Quantity * ci.Product.DiscountPrice);

            return Json(new { success = true, totalPrice });
        }


        public class UpdateQuantityRequest
        {
            public int CartItemId { get; set; }
            public int Quantity { get; set; }
            public int CartID { get; set; }
        }

        public async Task<IActionResult> AddToWishlist(int ProductID, int quantity = 1)
        {
            if ( ProductID == 0)
            {
                return Content("محصول انتخاب نشده است");
            }

            var user = await userManager.FindByNameAsync(User.Identity.Name);
            if (user == null)
            {
                TempData["ErrorMessage"] = "برای افزودن به لیست علاقه‌مندی، ابتدا وارد شوید.";
                return RedirectToAction("Login", "Account");
            }

            var wishlist = DB.Wishlists.SingleOrDefault(w => w.UserID == user.Id);
            if (wishlist == null)
            {
                var newWishlist = new Wishlist
                {
                    UserID = user.Id
                };
                DB.Wishlists.Add(newWishlist);
                DB.SaveChanges();
                wishlist = newWishlist;
            }

            var wishlistItem = DB.WishlistItems.FirstOrDefault(wi => wi.WishlistID == wishlist.ID && wi.ProductID == ProductID);
            if (wishlistItem == null)
            {
                wishlistItem = new WishlistItem
                {
                    WishlistID = wishlist.ID,
                    ProductID = ProductID,
                    Quantity = quantity
                };
                DB.WishlistItems.Add(wishlistItem);
            }
            else
            {
                wishlistItem.Quantity += quantity;
                DB.WishlistItems.Update(wishlistItem);
            }

            DB.SaveChanges();

            TempData["SuccessMessage"] = "محصول با موفقیت به لیست علاقه‌مندی اضافه شد.";
            return RedirectToAction("ShowProduct", "Shop");
        }
		public async Task<IActionResult> RemoveFromWishlist(int id)
		{
			var user = await userManager.FindByNameAsync(User.Identity.Name);
			if (user == null)
			{
				TempData["ErrorMessage"] = "ابتدا وارد حساب کاربری خود شوید.";
				return RedirectToAction("Login", "Account");
			}

			var wishlistItem = DB.WishlistItems.FirstOrDefault(wi => wi.ID == id);
			if (wishlistItem != null)
			{
				DB.WishlistItems.Remove(wishlistItem);
				DB.SaveChanges();
				TempData["ErrorMessage"] = "محصول با موفقیت از لیست علاقه‌مندی حذف شد.";
			}

			return RedirectToAction("Wishlist");
		}
        public async Task<IActionResult> CreateOrder()
        {
            var user = await userManager.FindByNameAsync(User.Identity.Name);

            if (user != null)
            {
                // پیدا کردن سبد خرید کاربر
                var cart = DB.Carts.FirstOrDefault(x => x.UserID == user.Id);
                var cartItem = DB.CartItems.Where(x => x.CartID == cart.ID).Include(x => x.Product).ThenInclude(p => p.productImages).ToList();

                if (cart == null || !cart.CartItems.Any())
                {
                    TempData["ErrorMessage"] = "سبد خرید شما خالی است.";
                    return RedirectToAction("ShowProduct", "Shop");
                }

                // ایجاد سفارش جدید
                var order = new Order
                {
                    UserID = user.Id,
                    OrderDate = DateTime.Now,
                    
                    TotalPrice = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.DiscountPrice),
                    OrderItems = cart.CartItems.Select(ci => new OrderItem
                    {
                        ProductID = ci.ProductID,
                        Quantity = ci.Quantity,
                        Price = ci.Product.DiscountPrice
                    }).ToList()
                };

                // اضافه کردن سفارش جدید به پایگاه داده
                DB.Orders.Add(order);
                await DB.SaveChangesAsync();  // ذخیره سفارش جدید

                // حذف آیتم‌های سبد خرید
                DB.CartItems.RemoveRange(cart.CartItems);
                DB.SaveChanges();  // حذف آیتم‌های سبد خرید از پایگاه داده

                TempData["SuccessMessage"] = "سفارش شما با موفقیت ثبت شد.";
                return RedirectToAction("OrderConfirmation", new { orderId = order.ID });
            }

            // در صورتی که کاربر وارد نشده باشد
            TempData["ErrorMessage"] = "ابتدا وارد حساب کاربری شوید.";
            return RedirectToAction("Login", "Account");
        }
    }



}
