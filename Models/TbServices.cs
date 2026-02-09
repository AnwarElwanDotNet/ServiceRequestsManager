using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Models
{
    public class TbServices
    {
        public TbServices()
        {
            TbServiesProviders = new HashSet<TbServiesProviders>();
            tbRequests = new HashSet<TbRequests>();
        }
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Please Enter Service Name")]
        public string Name { get; set; } = "";
        [ValidateNever]
        public string? Description { get; set; } = "";
        [ValidateNever]
        public ICollection<TbServiesProviders>? TbServiesProviders { get; set; }
        [ValidateNever]
        public ICollection<TbRequests>? tbRequests { get; set; }
    }
}
