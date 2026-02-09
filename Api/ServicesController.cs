using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceConnect.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        // GET: api/<ServicesController>
       private readonly IServices _ClsServices;
        public ServicesController(IServices services)
        {
            _ClsServices = services;
        }
        [HttpGet]
        public ApiRespone<List<ApiServices>> Get()
        {
            try
            {
                var services = _ClsServices.GetAllSevices().Select(s=> new ApiServices
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
                }).ToList();

                return new ApiRespone<List<ApiServices>>
                {
                    Data = services,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<List<ApiServices>> 
                { 
                Data = null,
                Success = false,
                 Message = "Failure"
                };
            }
        }

        // GET api/<ServicesController>/5
        [HttpGet("{id:int}")]
        public ApiRespone<ApiServices> GetServiceById(int id)
        {
           try
            {
                var service = _ClsServices.Edit(id);
                var ServiceDto = new ApiServices
                {
                    Id = service.Id,
                    Name = service.Name,
                    Description = service.Description
                };

                return new ApiRespone<ApiServices> { Data = ServiceDto, Success = true, Message = "Success" };
            }
            catch
            {
                return new ApiRespone<ApiServices> { Data = null, Success = false, Message = "Failure" };

            }
        }

        // POST api/<ServicesController>
        [HttpPost]
        [Route("Add")]
        public ApiRespone<string> Post([FromBody] TbServices Services)
        {
            try
            {
                _ClsServices.Save(Services);
                return new ApiRespone<string> {
                    Data = "Saved Success",
                    Success = true,
                    Message =  "Success"
                };


            }
            catch
            {
                return new ApiRespone<string> {
                    Data = "Saved Failure",
                    Success = false,
                    Message = "Failure"
                };
            }
        }

        // PUT api/<ServicesController>/5
        [HttpPost("Delete")]
        public ApiRespone<string> Delete([FromBody] int id)
        {
            try
            {
                _ClsServices.Delete(id);
                return new ApiRespone<string>
                {
                    Data = "Delete Success",
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<string>
                {
                    Data = "Delete Failure",
                    Success = false,
                    Message = "Failure"
                };
            }
        }

       
    }
}
