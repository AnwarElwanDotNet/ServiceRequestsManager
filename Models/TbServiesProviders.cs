using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Models
{
    public class TbServiesProviders
    {
        [Key]
        public int Id { get; set; }
        public int ServiesId { get; set; }
        public int ProvideId { get; set; }
        public decimal Price { get; set; }
        public TbServices? tbServices { get; set; }
        public TbProvides? tbProvides { get; set; }
    }
}
