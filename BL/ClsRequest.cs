using Microsoft.EntityFrameworkCore;
using ServiceConnect.Api;
using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public class ClsRequest : IRequest
    {
        ServiceConnectContext _dbContext;
        public ClsRequest(ServiceConnectContext serviceConnectContext)
        {
            _dbContext = serviceConnectContext;
        }

        public bool Delete(int? id)
        {
           try
            {
                var DeleteRequest = _dbContext.TbRequests.FirstOrDefault(r=>r.Id==id);
                if(DeleteRequest == null)
                {
                    return false;
                }
                _dbContext.TbRequests.Remove(DeleteRequest);
                _dbContext.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        public List<RequestResponse> GetAllRequests()
        {
            try
            {
                var Requests = _dbContext.TbRequests.Select(r => new RequestResponse
                {
                    Id = r.Id,
                    CustomerName = r.tbCustomers.Name,
                    Email = r.tbCustomers.Email,
                    ServiceName = r.tbServices.Name,
                    provideName = r.tbProvides.Name,
                    CreatedDate = r.CreatedDate,
                    EndDate = r.EndDate
                }).ToList();


                return Requests;
            }
            catch(Exception ex)
            {
                Console.Write(ex.Message);
                return new List<RequestResponse>();
            }
        }

        public RequestResponse GetRequestById(int? id)
        {
            try
            {
                var Request = _dbContext.TbRequests.Where(r => r.Id == id)
                    .Select(r => new RequestResponse
                    {
                        Id = r.Id,
                        CustomerName = r.tbCustomers.Name,
                        Email = r.tbCustomers.Email,
                        ServiceName = r.tbServices.Name,
                        provideName = r.tbProvides.Name,
                        CreatedDate = r.CreatedDate,
                        EndDate = r.EndDate
                    }).FirstOrDefault();

                return Request;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return new RequestResponse();
            }

        }

        public bool Save(int? serviceId, int? provideId)
        {
            try
            {
               
                var customerId = _dbContext.TbCustomers.Max(c => c.Id);

                if (serviceId == null || provideId == null)
                {
                    return false;
                }
                _dbContext.TbRequests.Add(new TbRequests
                {
                    ServiesId = serviceId.Value,
                    ProvideId = provideId.Value,
                    CustomerId = customerId,
                    CreatedDate = DateTime.Now,
                    EndDate = DateTime.Now.AddDays(7)

                });
                _dbContext.SaveChanges();
                return true;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
    }
}
