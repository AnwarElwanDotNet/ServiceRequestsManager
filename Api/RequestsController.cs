using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using ServiceConnect.BL;
using ServiceConnect.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ServiceConnect.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RequestsController : ControllerBase
    {
        private readonly IRequest _Clsrequest;
        private readonly IServices _ClsServices;
        private readonly IProviders _ClsProviders;
        public RequestsController(IRequest request, IServices services, IProviders clsProviders)
        {
            _Clsrequest = request;
            _ClsServices = services;
            _ClsProviders = clsProviders;
        }
        // GET: api/<RequestsController>
        [HttpGet]
        public ApiRespone<List<RequestResponse>> Get()
        {
            try
            {
                var Requests = _Clsrequest.GetAllRequests();
                return new ApiRespone<List<RequestResponse>>
                {
                    Data = Requests,
                    Success = true,
                    Message = "Success"
                };
                
            }
            catch
            {
                return new ApiRespone<List<RequestResponse>>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }
        }

        // GET api/<RequestsController>/5
        [HttpGet("{id:int}")]
        public ApiRespone<RequestResponse> Get(int id)
        {
            try
            {
                var request = _Clsrequest.GetRequestById(id);
                return new ApiRespone<RequestResponse>
                {
                    Data = request,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<RequestResponse>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }
        }



        [HttpGet("Services")]
        public ApiRespone<List<ApiServices>> GetAllServices()
        {
            try
            {
                var services = _ClsServices.GetAllSevices().Select(s => new ApiServices
                {
                    Id = s.Id,
                    Name = s.Name,
                    Description = s.Description
                }).ToList(); ;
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



        [HttpGet("Providers")]
        public ApiRespone<List<ApiProviders>> GetAllProviders()
        {
            try
            {
                var providers = _ClsProviders.GetAllProviders().Select(p => new ApiProviders
                {
                    Id = p.Id,
                    Name = p.Name,
                    Age = p.Age,
                    Email = p.Email,
                    PhoneNumber = p.PhoneNumber,
                    Description = p.Description

                }).ToList(); ;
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


        // POST api/<RequestsController>
        [HttpPost("Add")]
        public ApiRespone<string> Post([FromBody] RequestCreateDto AddRequests)
        {
            try
            {
                if(AddRequests.ServiceId <= 0 || AddRequests.ProvideId <= 0)
                {
                    return new ApiRespone<string>
                    {
                        Data = null,
                        Success = false,
                        Message = "ServiceId or ProvideId is required"
                    };
                }
                _Clsrequest.Save(AddRequests.ServiceId, AddRequests.ProvideId);
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }

        }

   

        // DELETE api/<RequestsController>/5
        [HttpPost("Delete")]
        public ApiRespone<string> Delete([FromBody] int id)
        {
            try
            {
                _Clsrequest.Delete(id);
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = true,
                    Message = "Success"
                };
            }
            catch
            {
                return new ApiRespone<string>
                {
                    Data = null,
                    Success = false,
                    Message = "Failure"
                };
            }
        }
    }
}
