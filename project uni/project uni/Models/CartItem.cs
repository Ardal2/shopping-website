using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class CartItem
    {
        public int ID { get; set; }

        public int Quantity { get; set; }
        public int CartItemID { get; set; }
        public int CartID { get; set; }
        [ForeignKey("CartID")]
        public Cart Cart { get; set; }
        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public Product Product { get; set; }
        






    }
}
