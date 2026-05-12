using ProniaNew.Models.Base;

namespace ProniaNew.Models
{
    public class Tag :BaseEntity
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; }
    }
}
