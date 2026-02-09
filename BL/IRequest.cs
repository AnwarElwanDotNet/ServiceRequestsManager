using ServiceConnect.Api;
using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public interface IRequest
    {
        public List<RequestResponse> GetAllRequests();
        public RequestResponse GetRequestById(int? id);
        public bool Save(int? serviceId,int? provideId);
        public bool Delete(int? id);
    }
}
