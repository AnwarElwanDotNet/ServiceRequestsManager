using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceConnect.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomers _ClsCustomers;
        public CustomersController(ICustomers customers)
        {
            _ClsCustomers = customers;
        }
        // GET: api/<CustomersController>
        [HttpGet]
        public ApiRespone<List<ApiCustomers>> Get()
        {
            try
            {
                var customers = _ClsCustomers.GetAllCustomers().Select(c=> new ApiCustomers
                {
                    Id = c.Id,
                    Name = c.Name,
                    Age = c.Age,
                    Address = c.Address,
                    Email = c.Email,
                    PhoneNumber = c.PhoneNumber,
                    
                }).ToList();
                return new ApiRespone<List<ApiCustomers>>
                {
                    Data = customers,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<List<ApiCustomers>>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }
        }

        // GET api/<CustomersController>/5
        [HttpGet("{id:int}")]
        public ApiRespone<ApiCustomers> Get(int id)
        {
            try
            {
                var customer = _ClsCustomers.GetCustomerById(id);
                var CustomerDto = new ApiCustomers
                {
                    Id = customer.Id,
                    Name = customer.Name,
                    Age = customer.Age,
                    Address = customer.Address,
                    Email = customer.Email,
                    PhoneNumber = customer.PhoneNumber,
                };
                return new ApiRespone<ApiCustomers>
                {
                    Data = CustomerDto,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<ApiCustomers>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }

        }

        // POST api/<CustomersController>
        [HttpPost("Add")]
        public ApiRespone<string> Post([FromBody] TbCustomers customers)
        {
            try
            {
                _ClsCustomers.Save(customers);
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = true,
                    Message = "Saved Success"
                };
            }
            catch
            {
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = false,
                    Message = "Saved Failure"
                };
            }
        }

        

        // DELETE api/<CustomersController>/5
        [HttpPost("Delete")]
        public ApiRespone<string> Delete([FromBody] int id)
        {
            try
            {
                _ClsCustomers.Delete(id);
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = true,
                    Message = "Delete Success"
                };
            }
            catch
            {
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = false,
                    Message = "Delete Failure"
                };
            }
        }
    }
}
