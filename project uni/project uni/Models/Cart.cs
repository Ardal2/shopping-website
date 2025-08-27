using project_uni.Areas.Identity.Data;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class Cart
    {
        public int ID { get; set; }
        public string UserID { get; set; }
        [ForeignKey("UserID")]
        public ApplicationUser User { get; set; }
        public int CartID { get; set;}

        public ICollection<CartItem>CartItems { get; set; }=new List<CartItem>();

}
}
