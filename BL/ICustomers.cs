using ServiceConnect.Models;

namespace ServiceConnect.BL
{
    public interface ICustomers
    {
        public List<TbCustomers> GetAllCustomers();
        public bool Save(TbCustomers customers);
        public bool Delete(int? id);
        public TbCustomers GetCustomerById(int? id);
    }
}
