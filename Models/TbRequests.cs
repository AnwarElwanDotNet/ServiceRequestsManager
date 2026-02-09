using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Models
{
    public class TbRequests
    {
        [Key]
        public int Id { get; set; }
        public int ServiesId { get; set; }
        public int ProvideId { get; set; }
        public int CustomerId { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? EndDate { get; set; }
        [ValidateNever]
        public TbServices? tbServices { get; set; }
        [ValidateNever]

        public TbProvides? tbProvides { get; set; }
        [ValidateNever]

        public TbCustomers? tbCustomers { get; set; }
    }
}
