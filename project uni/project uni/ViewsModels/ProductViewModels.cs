using project_uni.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace project_uni.ViewsModels
{
    public class ProductViewsModels
    {

        public int ID { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        public string ProductName { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        public string? ProductDescription { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountPrice {  get; set; }
        
        public int ProductID { get; set; } = 0;

        public DateTime? Date { get; set; }

        public string? Productstate { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        [DataType(DataType.Currency)]
        public decimal price { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        public List<IFormFile> ProductImges { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        public int CatgoryID { get; set; }
        [ForeignKey("CatgoryID")]
        public IEnumerable<Catgory> Categories { get; set; }
        [Required(ErrorMessage = "وارد کردن نام کاربری الزامی است")]
        public int CompanyID { get; set; }
        [ForeignKey("CompanyID")]
        public IEnumerable<Company> Companies { get; set; }
       public List<int>SelectedColorIds { get; set; }
        public List<Color> AvailableColors { get;set; }
        public List<Product> Products { get; set; }

        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }

        public string SortOrder { get; set; }









    }
}

