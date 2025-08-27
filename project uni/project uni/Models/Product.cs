using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;

namespace project_uni.Models
{
    public class Product
    {
        
        public int ProductID { get; set; } = 0;
        public int ID { get; set; }
        [Required]
        public string ProductName { get; set; }
        [Required]
        public string? ProductDescription { get; set; }
        public decimal Discount { get; set; }
        public decimal DiscountPrice { get; set; }

        public DateTime? Date { get; set; }

        public string? Productstate { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        public decimal price { get; set;}        
        public int CatgoryID { get; set; }
        
        public Catgory Catgory { get; set; }
        public int CompanyID { get; set; }
        [ForeignKey("CompanyID")]
        
        public virtual ICollection<Color> Colors { get; set; }
        public List<Image> productImages { get; set; }
        public ICollection<CartItem> CartItems { get; set; }

        
    }
}
