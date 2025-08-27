using project_uni.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class Order
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public string UserID { get; set; } // شناسایی کاربر
        [ForeignKey("UserID")]
        public ApplicationUser User { get; set; }
       
        

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now; // تاریخ سفارش

        [Required]
        public decimal TotalPrice { get; set; } // مجموع قیمت سفارش

        public ICollection<OrderItem> OrderItems { get; set; } // آیتم‌های سفارش








    }
}
