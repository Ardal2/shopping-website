using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Microsoft.EntityFrameworkCore;
using project_uni.Data;
using project_uni.Models;
using project_uni.ViewsModels;
using System.IO;

namespace project_uni.Controllers
{
    public class ShopController : Controller
    {
        project_uniDB DB;
        public ShopController(project_uniDB _DB)
        {
            DB = _DB;
            
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddProduct()
        {
            var categories = DB.Catgories.ToList();
            var companies = DB.Companies.ToList();
            


            var viewModel = new ProductViewsModels

            {
                
                
                Categories = categories,
                Companies = companies,
                AvailableColors = DB.Colors.ToList(),
                


            };

            return View(viewModel);
        }
        public async Task<IActionResult> AddProductConfirmAsync(ProductViewsModels models)
        {
            // گرفتن دسته‌بندی‌ها از دیتابیس



            // ساخت ViewModel و مقداردهی فیلد Categories

            Product prd = new Product
            {
                
                ProductName = models.ProductName,
                price = models.price,
                ProductDescription = models.ProductDescription,
                CatgoryID = models.CatgoryID,
                Discount = models.Discount,
                DiscountPrice = models.price - (models.price * (models.Discount / 100)),
                productImages = new List<Image>(),
                Date = DateTime.Now,
                Colors = DB.Colors
                .Where(c => models.SelectedColorIds.Contains(c.ColorID))
                .ToList()

            };



          


            models.ProductImges.ForEach(x =>
            {
                if (x != null && x.Length > 0)
                {
                    byte[] b = new byte[x.Length];
                    x.OpenReadStream().Read(b, 0, b.Length);

                    if (b.Length > 0)
                    {
                        Image productImage = new Image { ImgData = b };
                        prd.productImages.Add(productImage);
                    }
                }
            });
            DB.Add(prd);
            if (DB.SaveChanges() == 1)
            {
                return RedirectToAction("Index");
            }
            else
            {
                return RedirectToAction("ShowProduct");
            }

        }

        public IActionResult ShowProduct(string sortOrder = "latest", int page = 1, int categoryId = 0, int companyId = 0)
        {
            int pageSize = 10; // تعداد محصولات در هر صفحه
            var productsQuery = DB.Products.Include(x => x.productImages).AsQueryable();

            // فیلتر بر اساس دسته‌بندی
            if (categoryId != 0)
            {
                productsQuery = productsQuery.Where(x => x.CatgoryID == categoryId);
            }

            // فیلتر بر اساس شرکت
            if (companyId != 0)
            {
                productsQuery = productsQuery.Where(y => y.CompanyID == companyId);
            }

            // اعمال مرتب‌سازی بر اساس فیلتر
            productsQuery = sortOrder switch
            {
                "latest" => productsQuery.OrderByDescending(p => p.Date),
                "highest" => productsQuery.OrderByDescending(p => p.DiscountPrice),
                "lowest" => productsQuery.OrderBy(p => p.DiscountPrice),
                _ => productsQuery.OrderBy(p => p.ProductName) // مرتب‌سازی پیش‌فرض
            };

            // محاسبه تعداد کل آیتم‌ها و صفحات
            int totalItems = productsQuery.Count();
            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            // گرفتن محصولات برای صفحه جاری
            var products = productsQuery
                            .Skip((page - 1) * pageSize) // رد کردن محصولات صفحات قبلی
                            .Take(pageSize)              // گرفتن تعداد مشخصی از محصولات
                            .ToList();

            // ارسال اطلاعات به View
            var model = new ProductViewsModels
            {
                Products = products,
                CurrentPage = page,
                TotalPages = totalPages,
                SortOrder = sortOrder // برای حفظ فیلتر در View
            };

            return View(model);
        }

        // نمایش محصول خاص
        public IActionResult Showoption(int id)
        {
            var product = DB.Products
                            .Include(x => x.productImages)
                            .FirstOrDefault(p => p.ID == id);

            // اگر محصول یافت نشد
            if (product == null)
            {
                return NotFound();
            }

            // ارسال محصول به View
            return View(product);
        }


        [HttpGet]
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
        
        
        
         
        


    }

}
