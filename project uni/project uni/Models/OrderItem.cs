using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace project_uni.Models
{
    public class OrderItem
    {
        [Key]
        public int ID { get; set; }

        [Required]
        public int OrderID { get; set; }
        [ForeignKey("OrderID")]
        public Order Order { get; set; }

        [Required]
        public int ProductID { get; set; } // محصول
        [ForeignKey("ProductID")]
        public Product Product { get; set; }

        [Required]
        public int Quantity { get; set; } // تعداد

        [Required]
        public decimal Price { get; set; } // قیمت
    }
    }
