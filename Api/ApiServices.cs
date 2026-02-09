using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace ServiceConnect.Api
{
    public class ApiServices
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; } = "";
    }
}
