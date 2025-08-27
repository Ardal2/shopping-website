using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class WishlistItem
    {
        public int ID { get; set; }
        public int WishlistItemID { get; set; }
       
        public int WishlistID { get; set; }
        [ForeignKey("WishlistID")]
        public Wishlist Wishlist { get; set; }
        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public Product Product { get; set; }
        public int Quantity { get; set; }
      
        
    }
}
