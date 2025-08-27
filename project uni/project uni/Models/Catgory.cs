namespace project_uni.Models
{
    public class Catgory
    {
        public int CatgoryID { get; set; }
        public int ID { get; set; } = 0;

        public string ProductCategoryName { get; set; }
        public string ProductCategoryDescription { get; set; }
        public ICollection<Product>Products { get; set; }
    }
}
