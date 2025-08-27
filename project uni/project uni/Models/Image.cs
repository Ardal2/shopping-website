using System.ComponentModel.DataAnnotations.Schema;

namespace project_uni.Models
{
    public class Image
    {
        public int ID { get; set; }
        
        public int ProductID { get; set; }
        [ForeignKey("ProductID")]
        public string? Img { get; set; }
        public byte[] ImgData { get; set; }


    }

}
