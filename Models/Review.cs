using ProniaNew.Models.Base;

namespace ProniaNew.Models
{
    public class Review:BaseEntity
    {
        public string Commet { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
