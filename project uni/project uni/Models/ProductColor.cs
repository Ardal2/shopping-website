using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class ProductColor
    {
        public int ID { get; set; }
        public int ColorID { get; set; }
        [ForeignKey("ColorID")]
        public string Colorname { get; set; }
        public string HexCode { get; set; }
        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public Product Product { get; set; }

    }
}
