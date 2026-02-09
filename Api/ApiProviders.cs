using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace ServiceConnect.Api
{
    public class ApiProviders
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public int Age { get; set; }

        public string Email { get; set; } = "";

        public string PhoneNumber { get; set; } = "";
        public string? Description { get; set; } = "";
    }
}
