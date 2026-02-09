using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceConnect.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProvidersController : ControllerBase
    {
        private readonly IProviders _ClsProviders;
        public ProvidersController(IProviders providers)
        {
            _ClsProviders = providers;
        }
        // GET: api/<ProvidersController>
        [HttpGet]
        public ApiRespone<List<ApiProviders>> Get()
        {
            try
            {
                var providers = _ClsProviders.GetAllProviders().Select(p=> new ApiProviders
                {
                    Id = p.Id,
                    Name = p.Name,
                    Age = p.Age,
                    Email = p.Email,
                    PhoneNumber = p.PhoneNumber,
                    Description = p.Description

                }).ToList();
                return new ApiRespone<List<ApiProviders>>
                {
                    Data = providers,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<List<ApiProviders>>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }

        }

        // GET api/<ProvidersController>/5
        [HttpGet("{id:int}")]
        public ApiRespone<ApiProviders> Get(int id)
        {
            try
            {
                var provide = _ClsProviders.Edit(id);
                var ProvideDto = new ApiProviders
                {
                    Id = provide.Id,
                    Name = provide.Name,
                    Age = provide.Age,
                    Email = provide.Email,
                    PhoneNumber = provide.PhoneNumber,
                    Description = provide.Description
                };
                return new ApiRespone<ApiProviders>
                {
                    Data = ProvideDto,
                    Success = true,
                    Message = "Success"
                };

            }
            catch
            {
                return new ApiRespone<ApiProviders>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }
        }

        // POST api/<ProvidersController>
        [HttpPost("Add")]
        public ApiRespone<string> Post([FromBody] TbProvides provides)
        {
            try
            {
                _ClsProviders.Save(provides);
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


        // DELETE api/<ProvidersController>/5
        [HttpPost("Delete")]
        public ApiRespone<string> Delete([FromBody] int id)
        {
            try
            {
                _ClsProviders.Delete(id);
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
                    Success = true,
                    Message = "Delete Failure"
                };
            }
        }
    }
}
