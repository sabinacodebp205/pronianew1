using ProniaNew.Models.Base;

namespace ProniaNew.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }

    }
}
