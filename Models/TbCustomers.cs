using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Models
{
    public class TbCustomers
    {
        public TbCustomers()
        {
            tbRequests = new HashSet<TbRequests>();
        }
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Please Enter Your Name?")]
        public string Name { get; set; } = "";
        [Required(ErrorMessage = "Please Enter Your Age?")]
        public int Age { get; set; }
        [Required(ErrorMessage = "Please Enter Your Address?")]
        public string Address { get; set; } = "";
        [Required(ErrorMessage = "Please Enter Your Email?")]
        public string Email { get; set; } = "";
        [Required(ErrorMessage = "Please Enter Your PhoneNumber?")]
        public string PhoneNumber { get; set; } = "";
        [ValidateNever]
        public ICollection<TbRequests>? tbRequests { get; set; }

    }
}
