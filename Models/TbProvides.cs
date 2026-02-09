using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Models
{
    public class TbProvides
    {
        public TbProvides()
        {
            TbServiesProviders = new HashSet<TbServiesProviders>();
            tbRequests = new HashSet<TbRequests>();
        }
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Please Enter a Provide Name")]
        public string Name { get; set; } = "";
        [Required(ErrorMessage = "Please Enter a Provide Age")]

        public int Age { get; set; }
        [Required(ErrorMessage = "Please Enter a Provide Email")]

        public string Email { get; set; } =  "";
        [Required(ErrorMessage = "Please Enter a Phone Number")]

        public string PhoneNumber { get; set; } = "";
        [ValidateNever]
        public string? Description { get; set; } = "";
        [ValidateNever]
        public ICollection<TbServiesProviders>? TbServiesProviders { get; set; }
        [ValidateNever]
        public ICollection<TbRequests>? tbRequests { get; set; }


    }
}
